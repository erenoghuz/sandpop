# Sandpop

English · [Türkçe](README.tr.md)

Sandpop is a small pixel-art hourglass timer that stays on top of your other windows on Windows.

<p align="center"><img src="docs/kum-saati.gif" width="270" alt="The hourglass flips, runs down for eight seconds, then shakes and flashes red"></p>

While working at my computer, I had to check on something at regular intervals. I needed an app that would teleport me back to it when it was time, so I made this one.

You set a time, click it, and the sand starts to fall. When the time is up, the hourglass shakes and turns red. If you're on another virtual desktop at that moment, it takes you back to the one it's on, even if you're watching a video in full screen:

<p align="center"><img src="docs/masaustu.gif" alt="Animated drawing: the timer is set on desktop 1, a video plays full screen on desktop 2, and when time is up the view returns to desktop 1, where the hourglass shakes"></p>

You can also pin it to a window. It then moves with that window and goes behind other windows along with it, but it still comes to the front when the time is up. If you're on another virtual desktop at that moment, the window comes to the front with it:

<p align="center"><img src="docs/sabitle.gif" alt="Animated drawing: the hourglass is pinned to a Notes window, moves with it, disappears behind a browser window, and comes to the front shaking when time is up"></p>

It makes no sound unless you turn the alarm on. If you exit in the middle of a countdown, it picks up from the same second the next time you open it.

There are six themes, each with its own alarm sound, and nine sizes. The menus are in English and Turkish.

![The six themes: Classic, Night, Forest, Ocean, Candy and Retro green](docs/temalar.png)

## Download

Get `Sandpop.exe` from the [latest release](../../releases/latest), put it in any folder and double-click it. There is nothing to install, and the file is only 60 KB.

The first time you open it, Windows may say "Windows protected your PC". That's because I haven't signed the file. Click **More info**, then **Run anyway**. If you'd rather not, you can [build it yourself](#build-from-source).

I use it on Windows 11. It may work on older versions too, but I can't promise that.

## How to use

| What you want | What to do |
|---|---|
| Start, pause or resume | Click the hourglass, or select it and press Space |
| Start over | Press the Copilot key |
| Set the time | Right-click → **Time** (up to 999 min 59 sec) |
| Change the theme or size | Right-click → **Look** |
| Move it | Drag it. It snaps to the edges and the middle of the screen |
| Pin it to a window | Right-click → **Pin to window**, then pick one. To undo it, **Unpin** in the same menu |
| Close it | Drag it to the trash can that appears, or right-click → **Exit** |

If your keyboard has no Copilot key, pick another shortcut in **Settings → Shortcut**.

The two ways of closing it are a little different: the trash can forgets the countdown, **Exit** remembers it.

## Good to know

**If you minimize the window it's pinned to**, the hourglass hides too, but it keeps counting and when the time is up it restores the window and shows up on top of it. To get it back sooner, open `Sandpop.exe` again. The pin is forgotten when you close the window or the app.

**Your settings** are saved in a file called `Sandpop.ini`, next to the exe. If Windows doesn't allow writing there, they go to `%APPDATA%\Sandpop`.

**The Copilot key** is caught with a keyboard hook, so that Copilot doesn't open when you press it. The hook only reacts to that one key and doesn't record what you type. If you choose another shortcut, or none, it's turned off, apart from the moment you're picking a new one.

**Your antivirus might complain.** The exe isn't signed and it can use a keyboard hook, and some antivirus programs don't like that combination. The code is all here if you want to check it before running anything.

The app never connects to the internet.

## Build from source

You don't need to install anything for this either, because Windows already comes with a C# compiler. Run this in the project folder:

```powershell
powershell -ExecutionPolicy Bypass -File derle.ps1
```

Everything is in one file, [Sandpop.cs](Sandpop.cs). The hourglass, the icon and the alarm sounds are all made in code. The names and comments are in Turkish.

## How it was made

The idea and the decisions are mine. I made the code and this page together with Claude, Anthropic's AI. I also tested it myself.

## License

[MIT](LICENSE). Use it, change it, share it. Just keep the license text with it.
