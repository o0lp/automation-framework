namespace Upmc.Automation.Domain.Data;

/// <summary>
/// html color names with hex and rgb values
/// </summary>
public class HtmlColorNames
{
    /// <summary>
    /// index of the color
    /// </summary>
    public int Index { get; set; }
    /// <summary>
    /// color name
    /// </summary>
    public string ColorName { get; set; }
    /// <summary>
    /// hex code of the color
    /// </summary>
    public string HexCode { get; set; }
    /// <summary>
    /// rgb color values
    /// </summary>
    public (int Red, int Green, int Blue) RgbColor { get; set; }
    /// <summary>
    /// indian red color
    /// </summary>
    public static HtmlColorNames IndianRed => new(_iterator, "IndianRed", "#CD5C5C", (205, 92, 92));
    /// <summary>
    /// light coral color
    /// </summary>
    public static HtmlColorNames LightCoral => new(++_iterator, "LightCoral", "#F08080", (240, 128, 128));
    /// <summary>
    /// salmon color
    /// </summary>
    public static HtmlColorNames Salmon => new(++_iterator, "Salmon", "#FA8072", (250, 128, 114));
    /// <summary>
    /// dark salmon color
    /// </summary>
    public static HtmlColorNames DarkSalmon => new(++_iterator, "DarkSalmon", "#E9967A", (233, 150, 122));
    /// <summary>
    /// light salmon color
    /// </summary>
    public static HtmlColorNames LightSalmon => new(++_iterator, "LightSalmon", "#FFA07A", (255, 160, 122));
    /// <summary>
    /// crimson color
    /// </summary>
    public static HtmlColorNames Crimson => new(++_iterator, "Crimson", "#DC143C", (220, 20, 60));
    /// <summary>
    /// red color
    /// </summary>
    public static HtmlColorNames Red => new(++_iterator, "Red", "#FF0000", (255, 0, 0));
    /// <summary>
    /// fire brick color
    /// </summary>
    public static HtmlColorNames FireBrick => new(++_iterator, "FireBrick", "#B22222", (178, 34, 34));
    /// <summary>
    /// dark red color
    /// </summary>
    public static HtmlColorNames DarkRed => new(++_iterator, "DarkRed", "#8B0000", (139, 0, 0));
    /// <summary>
    /// pink color
    /// </summary>
    public static HtmlColorNames Pink => new(++_iterator, "Pink", "#FFC0CB", (255, 192, 203));
    /// <summary>
    /// light pink color
    /// </summary>
    public static HtmlColorNames LightPink => new(++_iterator, "LightPink", "#FFB6C1", (255, 182, 193));
    /// <summary>
    /// hot pink color
    /// </summary>
    public static HtmlColorNames HotPink => new(++_iterator, "HotPink", "#FF69B4", (255, 105, 180));
    /// <summary>
    /// deep pink color
    /// </summary>
    public static HtmlColorNames DeepPink => new(++_iterator, "DeepPink", "#FF1493", (255, 20, 147));
    /// <summary>
    /// medium violet red color
    /// </summary>
    public static HtmlColorNames MediumVioletRed => new(++_iterator, "MediumVioletRed", "#C71585", (199, 21, 133));
    /// <summary>
    /// pale violet red color
    /// </summary>
    public static HtmlColorNames PaleVioletRed => new(++_iterator, "PaleVioletRed", "#DB7093", (219, 112, 147));
    /// <summary>
    /// coral color
    /// </summary>
    public static HtmlColorNames Coral => new(++_iterator, "Coral", "#FF7F50", (255, 127, 80));
    /// <summary>
    /// tomato color
    /// </summary>
    public static HtmlColorNames Tomato => new(++_iterator, "Tomato", "#FF6347", (255, 99, 71));
    /// <summary>
    /// orange red color
    /// </summary>
    public static HtmlColorNames OrangeRed => new(++_iterator, "OrangeRed", "#FF4500", (255, 69, 0));
    /// <summary>
    /// dark orange color
    /// </summary>
    public static HtmlColorNames DarkOrange => new(++_iterator, "DarkOrange", "#FF8C00", (255, 140, 0));
    /// <summary>
    /// orange color
    /// </summary>
    public static HtmlColorNames Orange => new(++_iterator, "Orange", "#FFA500", (255, 165, 0));
    /// <summary>
    /// gold color
    /// </summary>
    public static HtmlColorNames Gold => new(++_iterator, "Gold", "#FFD700", (255, 215, 0));
    /// <summary>
    /// yellow color
    /// </summary>
    public static HtmlColorNames Yellow => new(++_iterator, "Yellow", "#FFFF00", (255, 255, 0));
    /// <summary>
    /// light yellow color
    /// </summary>
    public static HtmlColorNames LightYellow => new(++_iterator, "LightYellow", "#FFFFE0", (255, 255, 224));
    /// <summary>
    /// lemon chiffon color
    /// </summary>
    public static HtmlColorNames LemonChiffon => new(++_iterator, "LemonChiffon", "#FFFACD", (255, 250, 205));
    /// <summary>
    /// light goldenrod yellow color
    /// </summary>
    public static HtmlColorNames LightGoldenrodYellow => new(++_iterator, "LightGoldenrodYellow", "#FAFAD2", (250, 250, 210));
    /// <summary>
    /// papayawhip color
    /// </summary>
    public static HtmlColorNames PapayaWhip => new(++_iterator, "PapayaWhip", "#FFEFD5", (255, 239, 213));
    /// <summary>
    /// moccasin color
    /// </summary>
    public static HtmlColorNames Moccasin => new(++_iterator, "Moccasin", "#FFE4B5", (255, 228, 181));
    /// <summary>
    /// peach puff color
    /// </summary>
    public static HtmlColorNames PeachPuff => new(++_iterator, "PeachPuff", "#FFDAB9", (255, 218, 185));
    /// <summary>
    /// pale goldenrod color
    /// </summary>
    public static HtmlColorNames PaleGoldenrod => new(++_iterator, "PaleGoldenrod", "#EEE8AA", (238, 232, 170));
    /// <summary>
    /// khaki color
    /// </summary>
    public static HtmlColorNames Khaki => new(++_iterator, "Khaki", "#F0E68C", (240, 230, 140));
    /// <summary>
    /// dark khaki color
    /// </summary>
    public static HtmlColorNames DarkKhaki => new(++_iterator, "DarkKhaki", "#BDB76B", (189, 183, 107));
    /// <summary>
    ///lavender color
    /// </summary>
    public static HtmlColorNames Lavender => new(++_iterator, "Lavender", "#E6E6FA", (230, 230, 250));
    /// <summary>
    /// thistle color
    /// </summary>
    public static HtmlColorNames Thistle => new(++_iterator, "Thistle", "#D8BFD8", (216, 191, 216));
    /// <summary>
    /// plum color
    /// </summary>
    public static HtmlColorNames Plum => new(++_iterator, "Plum", "#DDA0DD", (221, 160, 221));
    /// <summary>
    /// violet color
    /// </summary>
    public static HtmlColorNames Violet => new(++_iterator, "Violet", "#EE82EE", (238, 130, 238));
    /// <summary>
    /// orchid color
    /// </summary>
    public static HtmlColorNames Orchid => new(++_iterator, "Orchid", "#DA70D6", (218, 112, 214));
    /// <summary>
    /// fuchsia color
    /// </summary>
    public static HtmlColorNames Fuchsia => new(++_iterator, "Fuchsia", "#FF00FF", (255, 0, 255));
    /// <summary>
    /// magenta color
    /// </summary>
    public static HtmlColorNames Magenta => new(++_iterator, "Magenta", "#FF00FF", (255, 0, 255));
    /// <summary>
    /// medium orchid color
    /// </summary>
    public static HtmlColorNames MediumOrchid => new(++_iterator, "MediumOrchid", "#BA55D3", (186, 85, 211));
    /// <summary>
    /// medium purple color
    /// </summary>
    public static HtmlColorNames MediumPurple => new(++_iterator, "MediumPurple", "#9370DB", (147, 112, 219));
    /// <summary>
    /// rebecca purple color
    /// </summary>
    public static HtmlColorNames RebeccaPurple => new(++_iterator, "RebeccaPurple", "#663399", (102, 51, 153));
    /// <summary>
    /// blue violet color
    /// </summary>
    public static HtmlColorNames BlueViolet => new(++_iterator, "BlueViolet", "#8A2BE2", (138, 43, 226));
    /// <summary>
    /// dark violet color
    /// </summary>
    public static HtmlColorNames DarkViolet => new(++_iterator, "DarkViolet", "#9400D3", (148, 0, 211));
    /// <summary>
    /// dark orchid color
    /// </summary>
    public static HtmlColorNames DarkOrchid => new(++_iterator, "DarkOrchid", "#9932CC", (153, 50, 204));
    /// <summary>
    /// dark magenta color
    /// </summary>
    public static HtmlColorNames DarkMagenta => new(++_iterator, "DarkMagenta", "#8B008B", (139, 0, 139));
    /// <summary>
    /// purple color
    /// </summary>
    public static HtmlColorNames Purple => new(++_iterator, "Purple", "#800080", (128, 0, 128));
    /// <summary>
    /// indigo color
    /// </summary>
    public static HtmlColorNames Indigo => new(++_iterator, "Indigo", "#4B0082", (75, 0, 130));
    /// <summary>
    /// slate blue color
    /// </summary>
    public static HtmlColorNames SlateBlue => new(++_iterator, "SlateBlue", "#6A5ACD", (106, 90, 205));
    /// <summary>
    /// dark slate blue color
    /// </summary>
    public static HtmlColorNames DarkSlateBlue => new(++_iterator, "DarkSlateBlue", "#483D8B", (72, 61, 139));
    /// <summary>
    /// medium slate blue color
    /// </summary>
    public static HtmlColorNames MediumSlateBlue => new(++_iterator, "MediumSlateBlue", "#7B68EE", (123, 104, 238));
    /// <summary>
    /// green yellow color
    /// </summary>
    public static HtmlColorNames GreenYellow => new(++_iterator, "GreenYellow", "#ADFF2F", (173, 255, 47));
    /// <summary>
    /// chartreuse color
    /// </summary>
    public static HtmlColorNames Chartreuse => new(++_iterator, "Chartreuse", "#7FFF00", (127, 255, 0));
    /// <summary>
    /// lawn green color
    /// </summary>
    public static HtmlColorNames LawnGreen => new(++_iterator, "LawnGreen", "#7CFC00", (124, 252, 0));
    /// <summary>
    /// lime color
    /// </summary>
    public static HtmlColorNames Lime => new(++_iterator, "Lime", "#00FF00", (0, 255, 0));
    /// <summary>
    /// lime green color
    /// </summary>
    public static HtmlColorNames LimeGreen => new(++_iterator, "LimeGreen", "#32CD32", (50, 205, 50));
    /// <summary>
    /// pale green color
    /// </summary>
    public static HtmlColorNames PaleGreen => new(++_iterator, "PaleGreen", "#98FB98", (152, 251, 152));
    /// <summary>
    /// light green color
    /// </summary>
    public static HtmlColorNames LightGreen => new(++_iterator, "LightGreen", "#90EE90", (144, 238, 144));
    /// <summary>
    /// medium spring green color
    /// </summary>
    public static HtmlColorNames MediumSpringGreen => new(++_iterator, "MediumSpringGreen", "#00FA9A", (0, 250, 154));
    /// <summary>
    /// spring green color
    /// </summary>
    public static HtmlColorNames SpringGreen => new(++_iterator, "SpringGreen", "#00FF7F", (0, 255, 127));
    /// <summary>
    /// medium sea green color
    /// </summary>
    public static HtmlColorNames MediumSeaGreen => new(++_iterator, "MediumSeaGreen", "#3CB371", (60, 179, 113));
    /// <summary>
    /// sea green color
    /// </summary>
    public static HtmlColorNames SeaGreen => new(++_iterator, "SeaGreen", "#2E8B57", (46, 139, 87));
    /// <summary>
    /// forest green color
    /// </summary>
    public static HtmlColorNames ForestGreen => new(++_iterator, "ForestGreen", "#228B22", (34, 139, 34));
    /// <summary>
    /// green color
    /// </summary>
    public static HtmlColorNames Green => new(++_iterator, "Green", "#008000", (0, 128, 0));
    /// <summary>
    /// dark green color
    /// </summary>
    public static HtmlColorNames DarkGreen => new(++_iterator, "DarkGreen", "#006400", (0, 100, 0));
    /// <summary>
    /// yellow green color
    /// </summary>
    public static HtmlColorNames YellowGreen => new(++_iterator, "YellowGreen", "#9ACD32", (154, 205, 50));
    /// <summary>
    /// olive drab color
    /// </summary>
    public static HtmlColorNames OliveDrab => new(++_iterator, "OliveDrab", "#6B8E23", (107, 142, 35));
    /// <summary>
    /// olive color
    /// </summary>
    public static HtmlColorNames Olive => new(++_iterator, "Olive", "#808000", (128, 128, 0));
    /// <summary>
    /// dark olive green color
    /// </summary>
    public static HtmlColorNames DarkOliveGreen => new(++_iterator, "DarkOliveGreen", "#556B2F", (85, 107, 47));
    /// <summary>
    /// medium aquamarine color
    /// </summary>
    public static HtmlColorNames MediumAquamarine => new(++_iterator, "MediumAquamarine", "#66CDAA", (102, 205, 170));
    /// <summary>
    /// dark sea green color
    /// </summary>
    public static HtmlColorNames DarkSeaGreen => new(++_iterator, "DarkSeaGreen", "#8FBC8B", (143, 188, 139));
    /// <summary>
    /// light sea green color
    /// </summary>
    public static HtmlColorNames LightSeaGreen => new(++_iterator, "LightSeaGreen", "#20B2AA", (32, 178, 170));
    /// <summary>
    /// dark cyan color
    /// </summary>
    public static HtmlColorNames DarkCyan => new(++_iterator, "DarkCyan", "#008B8B", (0, 139, 139));
    /// <summary>
    /// teal color
    /// </summary>
    public static HtmlColorNames Teal => new(++_iterator, "Teal", "#008080", (0, 128, 128));
    /// <summary>
    /// aqua color
    /// </summary>
    public static HtmlColorNames Aqua => new(++_iterator, "Aqua", "#00FFFF", (0, 255, 255));
    /// <summary>
    /// cyan color
    /// </summary>
    public static HtmlColorNames Cyan => new(++_iterator, "Cyan", "#00FFFF", (0, 255, 255));
    /// <summary>
    /// light cyan color
    /// </summary>
    public static HtmlColorNames LightCyan => new(++_iterator, "LightCyan", "#E0FFFF", (224, 255, 255));
    /// <summary>
    /// pale turquoise color
    /// </summary>
    public static HtmlColorNames PaleTurquoise => new(++_iterator, "PaleTurquoise", "#AFEEEE", (175, 238, 238));
    /// <summary>
    /// aquamarine color
    /// </summary>
    public static HtmlColorNames Aquamarine => new(++_iterator, "Aquamarine", "#7FFFD4", (127, 255, 212));
    /// <summary>
    /// turquoise color
    /// </summary>
    public static HtmlColorNames Turquoise => new(++_iterator, "Turquoise", "#40E0D0", (64, 224, 208));
    /// <summary>
    /// medium turquoise color
    /// </summary>
    public static HtmlColorNames MediumTurquoise => new(++_iterator, "MediumTurquoise", "#48D1CC", (72, 209, 204));
    /// <summary>
    /// dark turquoise color
    /// </summary>
    public static HtmlColorNames DarkTurquoise => new(++_iterator, "DarkTurquoise", "#00CED1", (0, 206, 209));
    /// <summary>
    /// cadet blue color
    /// </summary>
    public static HtmlColorNames CadetBlue => new(++_iterator, "CadetBlue", "#5F9EA0", (95, 158, 160));
    /// <summary>
    /// steel blue color
    /// </summary>
    public static HtmlColorNames SteelBlue => new(++_iterator, "SteelBlue", "#4682B4", (70, 130, 180));
    /// <summary>
    /// light steel blue color
    /// </summary>
    public static HtmlColorNames LightSteelBlue => new(++_iterator, "LightSteelBlue", "#B0C4DE", (176, 196, 222));
    /// <summary>
    /// powder blue color
    /// </summary>
    public static HtmlColorNames PowderBlue => new(++_iterator, "PowderBlue", "#B0E0E6", (176, 224, 230));
    /// <summary>
    /// light blue color
    /// </summary>
    public static HtmlColorNames LightBlue => new(++_iterator, "LightBlue", "#ADD8E6", (173, 216, 230));
    /// <summary>
    /// sky blue color
    /// </summary>
    public static HtmlColorNames SkyBlue => new(++_iterator, "SkyBlue", "#87CEEB", (135, 206, 235));
    /// <summary>
    /// light sky blue color
    /// </summary>
    public static HtmlColorNames LightSkyBlue => new(++_iterator, "LightSkyBlue", "#87CEFA", (135, 206, 250));
    /// <summary>
    /// deep sky blue color
    /// </summary>
    public static HtmlColorNames DeepSkyBlue => new(++_iterator, "DeepSkyBlue", "#00BFFF", (0, 191, 255));
    /// <summary>
    /// dodger blue color
    /// </summary>
    public static HtmlColorNames DodgerBlue => new(++_iterator, "DodgerBlue", "#1E90FF", (30, 144, 255));
    /// <summary>
    /// cornflower blue color
    /// </summary>
    public static HtmlColorNames CornflowerBlue => new(++_iterator, "CornflowerBlue", "#6495ED", (100, 149, 237));
    /// <summary>
    /// royal blue color
    /// </summary>
    public static HtmlColorNames RoyalBlue => new(++_iterator, "RoyalBlue", "#4169E1", (65, 105, 225));
    /// <summary>
    /// blue color
    /// </summary>
    public static HtmlColorNames Blue => new(++_iterator, "Blue", "#0000FF", (0, 0, 255));
    /// <summary>
    /// medium blue color
    /// </summary>
    public static HtmlColorNames MediumBlue => new(++_iterator, "MediumBlue", "#0000CD", (0, 0, 205));
    /// <summary>
    /// dark blue color
    /// </summary>
    public static HtmlColorNames DarkBlue => new(++_iterator, "DarkBlue", "#00008B", (0, 0, 139));
    /// <summary>
    /// navy color
    /// </summary>
    public static HtmlColorNames Navy => new(++_iterator, "Navy", "#000080", (0, 0, 128));
    /// <summary>
    /// midnight blue color
    /// </summary>
    public static HtmlColorNames MidnightBlue => new(++_iterator, "MidnightBlue", "#191970", (25, 25, 112));
    /// <summary>
    /// cornsilk color
    /// </summary>
    public static HtmlColorNames Cornsilk => new(++_iterator, "Cornsilk", "#FFF8DC", (255, 248, 220));
    /// <summary>
    /// blanched almond color
    /// </summary>
    public static HtmlColorNames BlanchedAlmond => new(++_iterator, "BlanchedAlmond", "#FFEBCD", (255, 235, 205));
    /// <summary>
    /// bisque color
    /// </summary>
    public static HtmlColorNames Bisque => new(++_iterator, "Bisque", "#FFE4C4", (255, 228, 196));
    /// <summary>
    /// navajo white color
    /// </summary>
    public static HtmlColorNames NavajoWhite => new(++_iterator, "NavajoWhite", "#FFDEAD", (255, 222, 173));
    /// <summary>
    /// wheat color
    /// </summary>
    public static HtmlColorNames Wheat => new(++_iterator, "Wheat", "#F5DEB3", (245, 222, 179));
    /// <summary>
    /// burly wood color
    /// </summary>
    public static HtmlColorNames BurlyWood => new(++_iterator, "BurlyWood", "#DEB887", (222, 184, 135));
    /// <summary>
    /// tan color
    /// </summary>
    public static HtmlColorNames Tan => new(++_iterator, "Tan", "#D2B48C", (210, 180, 140));
    /// <summary>
    /// rosy brown color
    /// </summary>
    public static HtmlColorNames RosyBrown => new(++_iterator, "RosyBrown", "#BC8F8F", (188, 143, 143));
    /// <summary>
    /// sandy brown color
    /// </summary>
    public static HtmlColorNames SandyBrown => new(++_iterator, "SandyBrown", "#F4A460", (244, 164, 96));
    /// <summary>
    /// goldenrod color
    /// </summary>
    public static HtmlColorNames Goldenrod => new(++_iterator, "Goldenrod", "#DAA520", (218, 165, 32));
    /// <summary>
    /// dark goldenrod color
    /// </summary>
    public static HtmlColorNames DarkGoldenrod => new(++_iterator, "DarkGoldenrod", "#B8860B", (184, 134, 11));
    /// <summary>
    /// peru color
    /// </summary>
    public static HtmlColorNames Peru => new(++_iterator, "Peru", "#CD853F", (205, 133, 63));
    /// <summary>
    /// chocolate color
    /// </summary>
    public static HtmlColorNames Chocolate => new(++_iterator, "Chocolate", "#D2691E", (210, 105, 30));
    /// <summary>
    /// saddle brown color
    /// </summary>
    public static HtmlColorNames SaddleBrown => new(++_iterator, "SaddleBrown", "#8B4513", (139, 69, 19));
    /// <summary>
    /// sienna color
    /// </summary>
    public static HtmlColorNames Sienna => new(++_iterator, "Sienna", "#A0522D", (160, 82, 45));
    /// <summary>
    /// brown color
    /// </summary>
    public static HtmlColorNames Brown => new(++_iterator, "Brown", "#A52A2A", (165, 42, 42));
    /// <summary>
    /// maroon color
    /// </summary>
    public static HtmlColorNames Maroon => new(++_iterator, "Maroon", "#800000", (128, 0, 0));
    /// <summary>
    /// white color
    /// </summary>
    public static HtmlColorNames White => new(++_iterator, "White", "#FFFFFF", (255, 255, 255));
    /// <summary>
    /// snow color
    /// </summary>
    public static HtmlColorNames Snow => new(++_iterator, "Snow", "#FFFAFA", (255, 250, 250));
    /// <summary>
    /// honeydew color
    /// </summary>
    public static HtmlColorNames HoneyDew => new(++_iterator, "HoneyDew", "#F0FFF0", (240, 255, 240));
    /// <summary>
    /// mint cream color
    /// </summary>
    public static HtmlColorNames MintCream => new(++_iterator, "MintCream", "#F5FFFA", (245, 255, 250));
    /// <summary>
    /// azure color
    /// </summary>
    public static HtmlColorNames Azure => new(++_iterator, "Azure", "#F0FFFF", (240, 255, 255));
    /// <summary>
    /// alice blue color
    /// </summary>
    public static HtmlColorNames AliceBlue => new(++_iterator, "AliceBlue", "#F0F8FF", (240, 248, 255));
    /// <summary>
    /// ghost white color
    /// </summary>
    public static HtmlColorNames GhostWhite => new(++_iterator, "GhostWhite", "#F8F8FF", (248, 248, 255));
    /// <summary>
    /// white smoke color
    /// </summary>
    public static HtmlColorNames WhiteSmoke => new(++_iterator, "WhiteSmoke", "#F5F5F5", (245, 245, 245));
    /// <summary>
    /// sea shell color
    /// </summary>
    public static HtmlColorNames SeaShell => new(++_iterator, "SeaShell", "#FFF5EE", (255, 245, 238));
    /// <summary>
    /// beige color
    /// </summary>
    public static HtmlColorNames Beige => new(++_iterator, "Beige", "#F5F5DC", (245, 245, 220));
    /// <summary>
    /// old lace color
    /// </summary>
    public static HtmlColorNames OldLace => new(++_iterator, "OldLace", "#FDF5E6", (253, 245, 230));
    /// <summary>
    /// floral white color
    /// </summary>
    public static HtmlColorNames FloralWhite => new(++_iterator, "FloralWhite", "#FFFAF0", (255, 250, 240));
    /// <summary>
    /// ivory color
    /// </summary>
    public static HtmlColorNames Ivory => new(++_iterator, "Ivory", "#FFFFF0", (255, 255, 240));
    /// <summary>
    /// antique white color
    /// </summary>
    public static HtmlColorNames AntiqueWhite => new(++_iterator, "AntiqueWhite", "#FAEBD7", (250, 235, 215));
    /// <summary>
    /// linen color
    /// </summary>
    public static HtmlColorNames Linen => new(++_iterator, "Linen", "#FAF0E6", (250, 240, 230));
    /// <summary>
    /// lavender blush color
    /// </summary>
    public static HtmlColorNames LavenderBlush => new(++_iterator, "LavenderBlush", "#FFF0F5", (255, 240, 245));
    /// <summary>
    /// misty rose color
    /// </summary>
    public static HtmlColorNames MistyRose => new(++_iterator, "MistyRose", "#FFE4E1", (255, 228, 225));
    /// <summary>
    /// gainsboro color
    /// </summary>
    public static HtmlColorNames Gainsboro => new(++_iterator, "Gainsboro", "#DCDCDC", (220, 220, 220));
    /// <summary>
    /// light gray color
    /// </summary>
    public static HtmlColorNames LightGray => new(++_iterator, "LightGray", "#D3D3D3", (211, 211, 211));
    /// <summary>
    /// silver color
    /// </summary>
    public static HtmlColorNames Silver => new(++_iterator, "Silver", "#C0C0C0", (192, 192, 192));
    /// <summary>
    /// dark gray color
    /// </summary>
    public static HtmlColorNames DarkGray => new(++_iterator, "DarkGray", "#A9A9A9", (169, 169, 169));
    /// <summary>
    /// gray color
    /// </summary>
    public static HtmlColorNames Gray => new(++_iterator, "Gray", "#808080", (128, 128, 128));
    /// <summary>
    /// dim gray color
    /// </summary>
    public static HtmlColorNames DimGray => new(++_iterator, "DimGray", "#696969", (105, 105, 105));
    /// <summary>
    /// light slate gray color
    /// </summary>
    public static HtmlColorNames LightSlateGray => new(++_iterator, "LightSlateGray", "#778899", (119, 136, 153));
    /// <summary>
    /// slate gray color
    /// </summary>
    public static HtmlColorNames SlateGray => new(++_iterator, "SlateGray", "#708090", (112, 128, 144));
    /// <summary>
    /// dark slate gray color
    /// </summary>
    public static HtmlColorNames DarkSlateGray => new(++_iterator, "DarkSlateGray", "#2F4F4F", (47, 79, 79));
    /// <summary>
    /// black color
    /// </summary>
    public static HtmlColorNames Black => new(++_iterator, "Black", "#000000", (0, 0, 0));

    private HtmlColorNames(
        int index,
        string color,
        string hexCode,
        (int Red, int Green, int Blue) rgbColor)
    {
        Index = index;
        ColorName = color;
        HexCode = hexCode;
        RgbColor = rgbColor;
    }

    private static int _iterator = 0;
}