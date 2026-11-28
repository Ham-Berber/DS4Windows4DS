※ The feature I added is in the "touch-region" branch. Click "main ▾" near the top and select "touch-region", or click this link ---> https://github.com/Ham-Berber/DS4Windows4DS/tree/touch-region ※

This is the original project that I forked from ---> https://github.com/Pav-Osmolski/DS4Windows

I added a small modification to make playing DS games in RetroArch (or I guess any fullscreen emulator) more convenient.

![Screenshot that shows the modifications to DS4Windows](docs/images/IT_WORKS_2026-11-27.PNG)

As shown in the screenshot above, there is now an option to confine the mouse to a chosen region of the screen when using a DualShock 4's touchpad (could work for the DualSense too, idk).

Without confining the mouse like this, the DualShock 4's touch pad in "Absolute Mouse" mode is mapped to the entire monitor, which means only a small portion of the touch pad is usable for manipulating the touch screen when emulating DS games in RetroArch. By confining the mouse to a small region, you can map just that small region to the touch pad, allowing for the WHOLE entire touch pad to be usable, which makes it easier to be more precise.

For a 1920x1080p monitor, and emulating a DS game in RetroArch, in fullscreen, with integer scaling enabled, a top/bottom layout, and with no "screen gap", these parameters will keep your cursor within the touch screen:

Output Mode: Absolute Mouse

Limit to screen region ☑

Left (X): 704 (How far the left edge of the region we are making is from the left edge of your monitor)

Top (Y): 540 (How far the top edge of the region we are making is from the top edge of your monitor)

Width: 512

Height: 384

You will need to adjust these values if your monitor is a different resolution, you are not playing games integer-scaled, or with a screen gap, etc., etc....

I recommend taking a screenshot of your screen while a game is open (Windows Key + Alt + Print Screen in Windows 10), and then opening it in a image manipulator to work out the exact values you would need for your specific setup.

Credits and licensing from the original page ( https://github.com/Pav-Osmolski/DS4Windows ):

> ## Credits and licensing
> 
> Thanks to hbashton, Jays2Kings, Ryochan7, Schmaldeo, and contributors to DS4Windows, VIIPER, USB/IP and controller research. Special thanks to [Nefarius](https://github.com/nefarius) for ViGEm, which powered earlier DS4Windows versions, and HidHide, which helps prevent double input in this fork. [Support Nefarius's projects](https://docs.nefarius.at/Donations/)
> 
> DS4Windows combines [GPL-3.0](COPYING) code with [AGPL-3.0-only](AGPL-3.0.txt) code derived from [DS5 Bridge](https://github.com/SundayMoments/DS5_Bridge). See the [DS5 Bridge attribution](DS5-BRIDGE-NOTICE.txt) and [third-party notices](NOTICE.txt) for scope and terms. The [pid.codes allocation](https://pid.codes/1209/D10C/) identifies the VIIPER Generic Joystick.
> 
> DS4Windows is free and open source. If you would like to support my work on maintenance, controller testing and new features, you can [support me on Ko-fi](https://ko-fi.com/devilhood42).

(To clarify, the Ko-fi link above is for Pav-Osmolski/DS4Windows, NOT for my fork.)
