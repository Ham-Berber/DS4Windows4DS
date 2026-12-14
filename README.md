> [!IMPORTANT]
> If you are looking to make playing DS games in RetroArch with a DualShock 4 / DualSense touch pad more convenient, I recommend using this instead: https://github.com/Ham-Berber/melonds-ds4. It automatically defines a region for the touch pad and adapts to any changes in layout, among many more nifty features. However, this fork will remain up in case some people find it useful nonetheless.

This is a fork of Pav-Osmolski/DS4Windows ( https://github.com/Pav-Osmolski/DS4Windows ) that adds the ability to limit the mouse cursor to a region of the screen when using the touch pad in "absolute mode" (your computer mouse will be unaffected). Since the touch pad is normally mapped to your entire monitor screen, only a small part of the touch pad was actually be usable for manipulating the bottom screen / touch screen of an emulated DS game. By using this fork to limit the cursor to just the region of your screen where the emulated bottom screen / touch screen actually is, the entire touch pad becomes usable. This makes it much easier to be precise in manipulating an emulated touch screen with the touch pad, and therefore more convenient for actually playing DS games with it.
<BR>
<BR>
<BR>
![Screenshot 1](docs/guide/Screenshot_(17224)_2_red_circle.png)\
Set the touch pad's Output Mode to "Absolute Mouse" in order to reveal the "Limit to screen region" feature.
<BR>
<BR>
<BR>
![Screenshot 2](docs/guide/ds4ds_05_red_circle.png)\
The new features are circled in red here. Ensure "limit to screen region" is checked.

Left (X): This is where the left edge of the region begins.\
Top (Y): This is where the top edge of the region begins.\
Width / Height: This is the size of the region.

To work out what values you would need, I recommend taking a screenshot of your entire screen while you are emulating a DS game in RetroArch (like with Windows + PrtScn, or Windows + Alt + PrtScn), and then opening the screenshot in an image editor.
<BR>
<BR>
<BR>
![A](docs/guide/DS4W4DS_Hybrid_(Focus_Top)_Example.png)\
To give an example, if you have a 1920 x 1080 resolution monitor and are running RetroArch with integer scaling enabled:\
Settings --> Video --> Scaling --> Integer Scale: ON\
And melonDS DS with this layout:\
Main Menu --> Quick Menu --> Core Options --> Screen --> Layout #1: Hybrid (Focus Top)\
(I also recommend setting Hybrid Small Screen Mode to "Show Opposite Screen".)\
Then you would use these values:\
Left (X): 1216, Top (Y): 540, Width: 512, Height: 384.
<BR>
<BR>
<BR>
![B](docs/guide/DS4W4DS_Top-Bottom+64pxGap_Example.png)\
Here's another example for the following settings:\
Your monitor's resolution: 1920x1080\
Settings --> Video --> Scaling --> Integer Scale: ON\
Main Menu --> Quick Menu --> Core Options --> Screen --> Layout #1: Top/Bottom\
Main Menu --> Quick Menu --> Core Options --> Screen --> Screen Gap: 64px\
The values would be:\
Left (X): 704, Top (Y): 604, Width: 512, Height: 384.

## Acknowledgements

DS4Windows4DS is a fork of [Pav-Osmolski's DS4Windows](https://github.com/Pav-Osmolski/DS4Windows).

Special thanks to:

- [Pav-Osmolski](https://github.com/Pav-Osmolski) for maintaining the version of DS4Windows upon which this fork is based.
- [hbashton](https://github.com/hbashton), [Schmaldeo](https://github.com/schmaldeo), and [Ryochan7](https://github.com/Ryochan7) for their continued development of DS4Windows over the years.
- [Jays2Kings](https://github.com/Jays2Kings) for creating the original DS4Windows.
- [Nefarius](https://github.com/nefarius) for developing ViGEm and HidHide.
- [SundayMoments](https://github.com/SundayMoments) for developing DS5 Bridge.
- Everyone else who has contributed to DS4Windows and its associated projects over the years.

See [contributors.md](contributors.md) and [NOTICE.txt](NOTICE.txt) for additional credits and third-party license information.
