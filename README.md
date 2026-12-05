# Reaction

Reaction is a simple desktop app that measures your visual reaction time.
When the test area changes from red to green, click it as quickly as you can. Each test measures five responses and uses the median as your result.

Reaction time tests are commonly used in psychology, gaming, and sports training to measure how quickly a person can respond to a visual stimulus.

The dashboard shows a line chart of saved test results, your fastest saved result, and the average of your saved results. Reaction stores history locally in `%LOCALAPPDATA%\Reaction\history.json`.

## Screenshots
![Dashboard](Screenshots/dashboard.png)

![Reaction screencapture](Screenshots/reaction.gif)

## Typical Reaction Times

Human reaction times vary depending on the type of stimulus and the individual.

| Category                  | Typical Visual Reaction Time |
| ------------------------- | ---------------------------- |
| Average adult             | 220–250 ms                   |
| Gamers / athletes	        | 180–220 ms                   |
| Elite competitive players | 150–190 ms                   |


Reaction time naturally fluctuates from attempt to attempt, so it’s best to run several trials and look at your average or fastest result.

## Why Use a Desktop App?

Many reaction tests are available as web apps, but a native desktop application has a few advantages when measuring timing:

- **Lower input latency** – Mouse events reach the application with fewer layers than in a browser.
- **High-resolution timing** – The app uses a high-precision system timer to measure elapsed time.
- **Less background overhead** – Web pages may be affected by browser processes, extensions, background tabs, and scripts.
- **More consistent timing** – A dedicated application avoids the browser event loop and JavaScript scheduling delays.

These factors help reduce timing jitter and produce more consistent measurements.

## Accuracy Notes

Even with a native application, several factors limit the precision of any software-based reaction test:

- **Monitor refresh rate** – On a 60 Hz display, frames update every ~16.7 ms.
- **Input hardware latency** – Mouse electronics introduce small delays.
- **Human variability** – Reaction time varies slightly each attempt.

Because of these limits, the result should be viewed as an **approximate measurement**, but it is still useful for comparing performance between trials.

## Running the app

### Running without installing

1. Download `Reaction.exe` from the latest release on the **GitHub Releases** page.
2. Double-click the downloaded file to start the application.

### Installing

1. Download the latest installer from the **GitHub Releases** page.
2. Run the installer.
3. Launch the application.

Currently **Windows is the only supported platform**.

## Usage

1. Choose **New test** on the dashboard.
2. Click the test area to start an attempt. After a random delay, the background changes from red to green.
3. Click the test area as quickly as you can. An early click restarts the current attempt and keeps earlier, valid attempts.
4. Complete five valid attempts. Choose **Save result** to add the median to your history, or **Discard result** to return to the dashboard.

## Tips
- Focus on the center of the screen.
- Keep your hand relaxed and ready to click.
- Run multiple tests and compare your average reaction time.
- Use a display with a high refresh rate (i.e. 120 Hz or more)

## License

MIT License.
