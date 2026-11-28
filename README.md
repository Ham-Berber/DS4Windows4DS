※ The feature I added is in the "touch-region" branch. Click "main ▾" near the top and select "touch-region", or click this link ---> https://github.com/Ham-Berber/DS4Windows4DS/tree/touch-region ※

This is the original project that I forked from ---> https://github.com/Pav-Osmolski/DS4Windows

I added a small modification to make playing DS games in RetroArch (or I guess any fullscreen emulator) more convenient.

![Screenshot that shows the modifications to DS4Windows](docs/images/IT_WORKS_2026-11-27.PNG)

As seen in the screenshot above, an option is added to allow you to choose a region of the screen to constrain the mouse in when using a DualShock 4's touch pad (could work for the DualSense too, idk).

This way, you can use the WHOLE touch pad to manipulate the emulated bottom screen touch screen, instead of being limited to a tiny region of your touch pad. Now you can use the whole touch pad to interact with a small region on your monitor. This makes it much easier to be precise in games.

For a 1920x1080p monitor, and emulating a DS game in RetroArch, with integer scaling enabled, and with no "screen gap", these parameters will keep your cursor within the touch screen:

Limit to screen region ☑

Left (X): 704 (How far the left edge of the region we are making is from the left edge of your monitor)

Top (Y): 540 (How far the top edge of the region we are making is from the top edge of your monitor)

Width: 512

Height: 384

You will need to adjust these values if your monitor is a different resolution, you are not playing games integer-scaled, or with a screen gap, etc.

I recommend taking a screenshot of your game, and then opening it in a image manipulator to work out the exact values you would need for your specific setup.

Credits and licensing below, copied from the original page ( https://github.com/Pav-Osmolski/DS4Windows ):

## Credits and licensing

Thanks to hbashton, Jays2Kings, Ryochan7, Schmaldeo, and contributors to DS4Windows, VIIPER, USB/IP and controller research. Special thanks to [Nefarius](https://github.com/nefarius) for ViGEm, which powered earlier DS4Windows versions, and HidHide, which helps prevent double input in this fork. [Support Nefarius's projects](https://docs.nefarius.at/Donations/)

DS4Windows combines [GPL-3.0](COPYING) code with [AGPL-3.0-only](AGPL-3.0.txt) code derived from [DS5 Bridge](https://github.com/SundayMoments/DS5_Bridge). See the [DS5 Bridge attribution](DS5-BRIDGE-NOTICE.txt) and [third-party notices](NOTICE.txt) for scope and terms. The [pid.codes allocation](https://pid.codes/1209/D10C/) identifies the VIIPER Generic Joystick.

DS4Windows is free and open source. If you would like to support my work on maintenance, controller testing and new features, you can [support me on Ko-fi](https://ko-fi.com/devilhood42).
