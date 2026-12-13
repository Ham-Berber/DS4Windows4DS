> [!IMPORTANT]
> If you are looking to make playing DS games in RetroArch more convenient, I recommend using this instead: https://github.com/Ham-Berber/melonds-ds4. It has better integration, automatically adjusts when you change the layout, and other nice features. This fork will remain up in case some people find it useful anyway.

This is a fork of DS4Windows that allows you to limit the mouse to a region of the screen when using the touch pad (your computer mouse will be unaffected), which makes playing emulated DS games with a DualShock 4 controller more convenient.

![Screenshot 1](docs/guide/Screenshot_(17224)_2_red_circle.png)

![Screenshot 2](docs/guide/ds4ds_05_red_circle.png)

Left (X): This is where the left edge of the region begins.\
Top (Y): This is where the top edge of the region begins.\
Width / Height: This is the size of the region.

To work out what values you would need, I recommend taking a screenshot of the entire screen, and then opening the screenshot in an image editor.

Example:\
If you are running RetroArch with these settings:\
Settings --> Video --> Scaling --> Integer Scale: ON\
And melonDS DS with this layout:\
Main Menu --> Quick Menu --> Core Options --> Screen --> Layout #1: Hybrid (Focus Top)\
(I also recommend setting Hybrid Small Screen Mode to "Show Opposite Screen")

Then you would use these values:\
Left (X): 1216, Top (Y): 540, Width: 512, Height: 384.
