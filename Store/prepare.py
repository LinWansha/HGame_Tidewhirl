"""Check US listing text. With --pages, render two standalone public HTML files."""
from datetime import date
from html import escape
import os
from pathlib import Path
import re
import sys
from urllib.parse import urlparse

ROOT = Path(__file__).resolve().parent
MAX_LENGTHS = {
    "app-store/en-US/name": 30,
    "app-store/en-US/subtitle": 30,
    "app-store/en-US/promotional_text": 170,
    "app-store/en-US/description": 4000,
    "app-store/en-US/keywords": 100,
    "google-play/en-US/title": 30,
    "google-play/en-US/short_description": 80,
    "google-play/en-US/full_description": 4000,
    "google-play/en-US/release-notes": 500,
    "review-notes": 4000,
}
TOKEN = re.compile(r"\{\{([A-Z_]+)\}\}")
FIELDS = {"PUBLISHER_NAME", "PUBLIC_EMAIL", "EFFECTIVE_DATE", "PRIVACY_URL",
          "SUPPORT_URL", "APP_SERVICES", "WEBSITE_DATA", "SUPPORT_HANDLING"}


def check_listings():
    for key, limit in MAX_LENGTHS.items():
        text = (ROOT / f"{key}.txt").read_text(encoding="utf-8").strip()
        as_bytes = key.endswith("keywords") or key == "review-notes"
        size = len(text.encode("utf-8") if as_bytes else text)
        if size == 0 or size > limit or TOKEN.search(text):
            raise ValueError(f"Check {key}.txt ({size}/{limit})")
        if key.endswith("keywords") and any(len(k.strip()) < 3 for k in text.split(",")):
            raise ValueError("Use at least three characters per keyword")
        print(f"{key} {size}/{limit} {'bytes' if as_bytes else 'characters'}")


def templates():
    pages = {name: (ROOT / "templates" / name).read_text(encoding="utf-8")
             for name in ("support.html", "privacy.html")}
    if set(TOKEN.findall("".join(pages.values()))) != FIELDS:
        raise ValueError("Check template fields")
    return pages


def render(pages, settings):
    values = {name: settings.get(name, "").strip() for name in FIELDS}
    missing = sorted(k for k, v in values.items() if not v or "{{" in v or "}}" in v)
    if missing:
        raise ValueError("Missing publisher information: " + ", ".join(missing))
    date.fromisoformat(values["EFFECTIVE_DATE"])
    email = values["PUBLIC_EMAIL"]
    if not re.fullmatch(r"[a-zA-Z0-9_.+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}", email):
        raise ValueError("Check PUBLIC_EMAIL")
    public_hosts = [email.rsplit("@", 1)[1]]
    for key in ("SUPPORT_URL", "PRIVACY_URL"):
        url = urlparse(values[key])
        if (url.scheme != "https" or not url.hostname or "." not in url.hostname or
                url.username is not None or re.search(r"\s", values[key])):
            raise ValueError(f"Use a public HTTPS URL for {key}")
        public_hosts.append(url.hostname)
    for host in public_hosts:
        if re.search(r"(^|\.)(local|test|example|invalid|example\.(com|org|net))$", host, re.I):
            raise ValueError("Replace placeholder domains before publishing")
    if values["SUPPORT_URL"] == values["PRIVACY_URL"]:
        raise ValueError("Provide a separate URL for each page")
    return {name: TOKEN.sub(lambda m: escape(values[m[1]], quote=True), page)
            for name, page in pages.items()}


def main():
    if sys.argv[1:] not in ([], ["--pages"]):
        raise SystemExit("Usage: python3 Store/prepare.py [--pages]")
    check_listings()
    pages = templates()
    if "--pages" in sys.argv:
        rendered = render(pages, os.environ)
        output = ROOT / "out"
        output.mkdir(exist_ok=True)
        for name, html in rendered.items():
            (output / name).write_text(html, encoding="utf-8")
        print(f"Rendered two local pages in {output}. Nothing uploaded.")


if __name__ == "__main__":
    try:
        main()
    except ValueError as exc:
        raise SystemExit(str(exc))
