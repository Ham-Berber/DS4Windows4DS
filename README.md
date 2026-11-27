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
