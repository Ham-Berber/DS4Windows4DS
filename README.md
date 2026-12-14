> [!IMPORTANT]
> If you are looking to make playing DS games in RetroArch with a DualShock 4 / DualSense touch pad more convenient, I recommend using this instead: https://github.com/Ham-Berber/melonds-ds4. It automatically defines a region for the touch pad and adapts to any changes in layout. However, this fork will remain up in case some people find it useful for some reason.

This is a fork of Pav-Osmolski/DS4Windows ( https://github.com/Pav-Osmolski/DS4Windows ) that adds the ability to limit the mouse cursor to a region of the screen when using the touch pad in "absolute mode" (your computer mouse will be unaffected). Normally, only a small part of the touch pad would actually be usable for manipulating the bottom screen / touch screen when emulating DS games, since the touch pad is mapped to the entire monitor. However, if you limit the cursor to just the region of your screen where the emulated bottom screen / touch screen is, the entire touch pad becomes usable. This makes it much easier to be precise when using the touch pad to manipulate an emulated DS touch screen. This makes playing emulated DS games with a DualShock 4 or DualSense controller more convenient.

![Screenshot 1](docs/guide/Screenshot_(17224)_2_red_circle.png)\
Enable "Absolute Mouse" here.

![Screenshot 2](docs/guide/ds4ds_05_red_circle.png)\
The features are circled in red.

Left (X): This is where the left edge of the region begins.\
Top (Y): This is where the top edge of the region begins.\
Width / Height: This is the size of the region.

To work out what values you would need, I recommend taking a screenshot of your entire screen (like with Windows + PrtScn, or Windows + Alt + PrtScn), and then opening the screenshot in an image editor.

![A](docs/guide/DS4W4DS_Hybrid_(Focus_Top)_Example.png)\
To give an example, if you are running RetroArch with integer scaling enabled:\
Settings --> Video --> Scaling --> Integer Scale: ON\
And melonDS DS with this layout:\
Main Menu --> Quick Menu --> Core Options --> Screen --> Layout #1: Hybrid (Focus Top)\
(I also recommend setting Hybrid Small Screen Mode to "Show Opposite Screen".)
Then you would use these values:\
Left (X): 1216, Top (Y): 540, Width: 512, Height: 384.

![B](docs/guide/DS4W4DS_Top-Bottom+64pxGap_Example.png)\
Here's another example for the following settings:\
Settings --> Video --> Scaling --> Integer Scale: ON\
Main Menu --> Quick Menu --> Core Options --> Screen --> Layout #1: Top/Bottom\
Main Menu --> Quick Menu --> Core Options --> Screen --> Screen Gap: 64px\
