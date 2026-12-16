"""Replay the first island level through touch input and capture browser-only QA references."""
import os
import argparse
from pathlib import Path
from playwright.sync_api import sync_playwright

root = Path(__file__).resolve().parents[2]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("html", type=Path)
parser.add_argument("--out", type=Path, default=root / "Docs/Preview")
options = parser.parse_args()
options.out.mkdir(exist_ok=True,parents=True)

with sync_playwright() as pw:
    browser = pw.chromium.launch(executable_path=os.getenv("CHROMIUM"))
    page = browser.new_page(viewport={"width":390,"height":844},device_scale_factor=1.5,
                            has_touch=True,is_mobile=True,offline=True)
    errors = []
    page.on("pageerror",lambda e: errors.append(str(e)))
    page.on("console",lambda m: errors.append(m.text) if m.type=="error" else None)
    # Advance an explicit number of animation frames, without changing the game logic.
    page.add_init_script("""let nextFrame, currentTime;
        window.requestAnimationFrame = cb => {nextFrame = cb; return 1};
        window.tick = count => {
            currentTime ??= performance.now();
            for (let i=0; i<count; ++i) {currentTime += 100; nextFrame(currentTime)}
        };""")
    url = "http://localhost/Tidewhirl.html"
    page.route(url,lambda r:r.fulfill(path=options.html.resolve()))
    page.goto(url)
    page.wait_for_selector("main",state="detached",timeout=25000)
    def tick(count):
        page.evaluate("n=>window.tick(n)",count)
        assert not errors,errors
    def snap(name):
        page.screenshot(path=options.out/(name+".png"),timeout=15000)
    def tap(x,y):
        page.touchscreen.tap(x,y)
    tick(8)
    snap("level")
    row = 361 + (844-655)*.55 - 154
    for first,second in [(0,1),(10,18),(29,30),(28,36),(5,13),
                         (5,6),(8,9),(16,17),(33,34),(34,26)]:
        for i in [first,second]:
            tap(41+44*(i%8),row+44*(i//8))
        tick(28)
    assert page.evaluate('localStorage["Tidewhirl.level"]')=="2"
    assert page.evaluate('localStorage["Tidewhirl.star1"]')=="3"
    snap("result")
    tap(195,592)
    tick(6)
    snap("islands")
    tap(135,363)
    tick(6)
    tap(38,55)
    tick(3)
    tap(195,347)
    tick(3)
    tap(195,525)
    tick(6)
    snap("daily")
    assert not errors,errors
    browser.close()
    print("Level 1 reached three stars by touch. Four preview captures saved.")
