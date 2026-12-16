"""Check the self-contained game in Chromium without running an HTTP server."""
import argparse
import os
from pathlib import Path

from playwright.sync_api import sync_playwright


def exercise(browser, path, width, height, scale, mobile):
    errors = []
    requests = []
    page = browser.new_page(viewport={'width': width, 'height': height}, offline=True,
                            device_scale_factor=scale, is_mobile=mobile, has_touch=mobile)
    page.on('pageerror', lambda error: errors.append(str(error)))
    page.on('console', lambda m: errors.append(m.text) if m.type == 'error' else None)
    page.on('request', lambda req: requests.append(req.url) if req.url.startswith('http') else None)
    url = 'http://localhost/Tidewhirl.html'
    page.route(url, lambda route: route.fulfill(path=path))
    page.goto(url)
    page.wait_for_selector('main', state='detached', timeout=15000)
    page.wait_for_function('''() => {
        const c = document.querySelector("canvas");
        const pixels = c.getContext("2d").getImageData(0, 0, c.width, c.height).data;
        const samples = new Set();
        for (let i=0; i < pixels.length; i+=4*157) {
            samples.add(pixels[i]*65536 + pixels[i+1]*256 + pixels[i+2]);
            if (samples.size > 4) return true;
        }
        return false;
    }''', timeout=5000)
    canvas = page.locator('canvas')
    rect = canvas.bounding_box()
    assert abs(rect['width'] - min(width, height * .595)) < 1 and abs(rect['height'] - height) < 1
    assert abs(2 * rect['x'] + rect['width'] - width) < 1
    if mobile:
        canvas.tap()
    else:
        canvas.click()
        canvas.drag_to(canvas, source_position={'x': 70, 'y': 250},
                        target_position={'x': 150, 'y': 250})
    page.wait_for_timeout(250)
    page.keyboard.press('Escape')
    page.wait_for_timeout(250)
    assert not errors, errors
    assert requests == [url], requests
    page.close()
    print(f'Passed {width}×{height} at {scale}x, offline')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('path', type=Path)
    args = parser.parse_args()
    with sync_playwright() as playwright:
        chromium = playwright.chromium.launch(executable_path=os.getenv('CHROMIUM'))
        for size in ((390, 844, 3, True), (360, 640, 2, True), (1366, 768, 1, False)):
            exercise(chromium, args.path.resolve(), *size)
        chromium.close()
