var bgCol = make_colour_rgb(35, 31, 35);
var borderCol = make_colour_rgb(98, 82, 74);
var txtCol = make_colour_rgb(206, 194, 173);
var yShift = 0;

if (pressed)
{
    bgCol = make_colour_rgb(26, 23, 27);
    borderCol = make_colour_rgb(149, 121, 106);
    yShift = 1;
}
else if (enter)
{
    bgCol = make_colour_rgb(52, 44, 48);
    borderCol = make_colour_rgb(176, 146, 124);
    txtCol = make_colour_rgb(238, 232, 206);
}

var x1 = x;
var y1 = y;
var x2 = x + btnWidth - 1;
var y2 = y + btnHeight - 1;

draw_rectangle_color(x1, y1, x2, y2, bgCol, bgCol, bgCol, bgCol, false);
draw_rectangle_color(x1, y1, x2, y2, borderCol, borderCol, borderCol, borderCol, true);
scr_drawText(x + (btnWidth / 2), y + (btnHeight / 2) + yShift, text, txtCol, 1, 1, global.f_dmg);
