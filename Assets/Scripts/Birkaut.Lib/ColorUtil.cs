namespace Birkaut.Lib
{

	using UnityEngine;
	public static class ColorUtil
	{
		public static string ColorStringToName(string colorString)
		{
			return colorString switch
			{
				"RGBA(0.941, 0.973, 1.000, 1.000)" => "aliceBlue",
				"RGBA(0.980, 0.922, 0.843, 1.000)" => "antiqueWhite",
				"RGBA(0.498, 1.000, 0.831, 1.000)" => "aquamarine",
				"RGBA(0.941, 1.000, 1.000, 1.000)" => "azure",
				"RGBA(0.961, 0.961, 0.863, 1.000)" => "beige",
				"RGBA(1.000, 0.894, 0.769, 1.000)" => "bisque",
				"RGBA(0.000, 0.000, 0.000, 1.000)" => "black",
				"RGBA(1.000, 0.922, 0.804, 1.000)" => "blanchedAlmond",
				"RGBA(0.000, 0.000, 1.000, 1.000)" => "blue",
				"RGBA(0.541, 0.169, 0.886, 1.000)" => "blueViolet",
				"RGBA(0.647, 0.165, 0.165, 1.000)" => "brown",
				"RGBA(0.871, 0.722, 0.529, 1.000)" => "burlywood",
				"RGBA(0.373, 0.620, 0.627, 1.000)" => "cadetBlue",
				"RGBA(0.498, 1.000, 0.000, 1.000)" => "chartreuse",
				"RGBA(0.824, 0.412, 0.118, 1.000)" => "chocolate",
				"RGBA(0.000, 0.000, 0.000, 0.000)" => "clear",
				"RGBA(1.000, 0.498, 0.314, 1.000)" => "coral",
				"RGBA(0.392, 0.584, 0.929, 1.000)" => "cornflowerBlue",
				"RGBA(1.000, 0.973, 0.863, 1.000)" => "cornsilk",
				"RGBA(0.863, 0.078, 0.235, 1.000)" => "crimson",
				"RGBA(0.000, 1.000, 1.000, 1.000)" => "cyan",
				"RGBA(0.000, 0.000, 0.545, 1.000)" => "darkBlue",
				"RGBA(0.000, 0.545, 0.545, 1.000)" => "darkCyan",
				"RGBA(0.722, 0.525, 0.043, 1.000)" => "darkGoldenRod",
				"RGBA(0.663, 0.663, 0.663, 1.000)" => "darkGray",
				"RGBA(0.000, 0.392, 0.000, 1.000)" => "darkGreen",
				"RGBA(0.741, 0.718, 0.420, 1.000)" => "darkKhaki",
				"RGBA(0.545, 0.000, 0.545, 1.000)" => "darkMagenta",
				"RGBA(0.333, 0.420, 0.184, 1.000)" => "darkOliveGreen",
				"RGBA(1.000, 0.549, 0.000, 1.000)" => "darkOrange",
				"RGBA(0.600, 0.196, 0.800, 1.000)" => "darkOrchid",
				"RGBA(0.545, 0.000, 0.000, 1.000)" => "darkRed",
				"RGBA(0.914, 0.588, 0.478, 1.000)" => "darkSalmon",
				"RGBA(0.561, 0.737, 0.561, 1.000)" => "darkSeaGreen",
				"RGBA(0.282, 0.239, 0.545, 1.000)" => "darkSlateBlue",
				"RGBA(0.184, 0.310, 0.310, 1.000)" => "darkSlateGray",
				"RGBA(0.000, 0.808, 0.820, 1.000)" => "darkTurquoise",
				"RGBA(0.580, 0.000, 0.827, 1.000)" => "darkViolet",
				"RGBA(1.000, 0.078, 0.576, 1.000)" => "deepPink",
				"RGBA(0.000, 0.749, 1.000, 1.000)" => "deepSkyBlue",
				"RGBA(0.412, 0.412, 0.412, 1.000)" => "dimGray",
				"RGBA(0.118, 0.565, 1.000, 1.000)" => "dodgerBlue",
				"RGBA(0.698, 0.133, 0.133, 1.000)" => "firebrick",
				"RGBA(1.000, 0.980, 0.941, 1.000)" => "floralWhite",
				"RGBA(0.133, 0.545, 0.133, 1.000)" => "forestGreen",
				"RGBA(0.863, 0.863, 0.863, 1.000)" => "gainsboro",
				"RGBA(0.973, 0.973, 1.000, 1.000)" => "ghostWhite",
				"RGBA(1.000, 0.843, 0.000, 1.000)" => "gold",
				"RGBA(0.855, 0.647, 0.125, 1.000)" => "goldenRod",
				//"RGBA(0.500, 0.500, 0.500, 1.000)" => "gray",
				"RGBA(0.100, 0.100, 0.100, 1.000)" => "gray1",
				"RGBA(0.200, 0.200, 0.200, 1.000)" => "gray2",
				"RGBA(0.300, 0.300, 0.300, 1.000)" => "gray3",
				"RGBA(0.400, 0.400, 0.400, 1.000)" => "gray4",
				"RGBA(0.500, 0.500, 0.500, 1.000)" => "gray5",
				"RGBA(0.600, 0.600, 0.600, 1.000)" => "gray6",
				"RGBA(0.700, 0.700, 0.700, 1.000)" => "gray7",
				"RGBA(0.800, 0.800, 0.800, 1.000)" => "gray8",
				"RGBA(0.900, 0.900, 0.900, 1.000)" => "gray9",
				"RGBA(0.000, 1.000, 0.000, 1.000)" => "green",
				"RGBA(0.678, 1.000, 0.184, 1.000)" => "greenYellow",
				//"RGBA(0.500, 0.500, 0.500, 1.000)" => "grey",
				"RGBA(0.941, 1.000, 0.941, 1.000)" => "honeydew",
				"RGBA(1.000, 0.412, 0.706, 1.000)" => "hotPink",
				"RGBA(0.804, 0.361, 0.361, 1.000)" => "indianRed",
				"RGBA(0.294, 0.000, 0.510, 1.000)" => "indigo",
				"RGBA(1.000, 1.000, 0.941, 1.000)" => "ivory",
				"RGBA(0.941, 0.902, 0.549, 1.000)" => "khaki",
				"RGBA(0.902, 0.902, 0.980, 1.000)" => "lavender",
				"RGBA(1.000, 0.941, 0.961, 1.000)" => "lavenderBlush",
				"RGBA(0.486, 0.988, 0.000, 1.000)" => "lawnGreen",
				"RGBA(1.000, 0.980, 0.804, 1.000)" => "lemonChiffon",
				"RGBA(0.678, 0.847, 0.902, 1.000)" => "lightBlue",
				"RGBA(0.941, 0.502, 0.502, 1.000)" => "lightCoral",
				"RGBA(0.878, 1.000, 1.000, 1.000)" => "lightCyan",
				"RGBA(0.933, 0.867, 0.510, 1.000)" => "lightGoldenRod",
				"RGBA(0.980, 0.980, 0.824, 1.000)" => "lightGoldenRodYellow",
				"RGBA(0.827, 0.827, 0.827, 1.000)" => "lightGray",
				"RGBA(0.565, 0.933, 0.565, 1.000)" => "lightGreen",
				"RGBA(1.000, 0.714, 0.757, 1.000)" => "lightPink",
				"RGBA(1.000, 0.627, 0.478, 1.000)" => "lightSalmon",
				"RGBA(0.125, 0.698, 0.667, 1.000)" => "lightSeaGreen",
				"RGBA(0.529, 0.808, 0.980, 1.000)" => "lightSkyBlue",
				"RGBA(0.518, 0.439, 1.000, 1.000)" => "lightSlateBlue",
				"RGBA(0.467, 0.533, 0.600, 1.000)" => "lightSlateGray",
				"RGBA(0.690, 0.769, 0.871, 1.000)" => "lightSteelBlue",
				"RGBA(1.000, 1.000, 0.878, 1.000)" => "lightYellow",
				"RGBA(0.196, 0.804, 0.196, 1.000)" => "limeGreen",
				"RGBA(0.980, 0.941, 0.902, 1.000)" => "linen",
				"RGBA(1.000, 0.000, 1.000, 1.000)" => "magenta",
				"RGBA(0.690, 0.188, 0.376, 1.000)" => "maroon",
				"RGBA(0.400, 0.804, 0.667, 1.000)" => "mediumAquamarine",
				"RGBA(0.000, 0.000, 0.804, 1.000)" => "mediumBlue",
				"RGBA(0.729, 0.333, 0.827, 1.000)" => "mediumOrchid",
				"RGBA(0.576, 0.439, 0.859, 1.000)" => "mediumPurple",
				"RGBA(0.235, 0.702, 0.443, 1.000)" => "mediumSeaGreen",
				"RGBA(0.482, 0.408, 0.933, 1.000)" => "mediumSlateBlue",
				"RGBA(0.000, 0.980, 0.604, 1.000)" => "mediumSpringGreen",
				"RGBA(0.282, 0.820, 0.800, 1.000)" => "mediumTurquoise",
				"RGBA(0.780, 0.082, 0.522, 1.000)" => "mediumVioletRed",
				"RGBA(0.098, 0.098, 0.439, 1.000)" => "midnightBlue",
				"RGBA(0.961, 1.000, 0.980, 1.000)" => "mintCream",
				"RGBA(1.000, 0.894, 0.882, 1.000)" => "mistyRose",
				"RGBA(1.000, 0.894, 0.710, 1.000)" => "moccasin",
				"RGBA(1.000, 0.871, 0.678, 1.000)" => "navajoWhite",
				"RGBA(0.000, 0.000, 0.502, 1.000)" => "navyBlue",
				"RGBA(0.992, 0.961, 0.902, 1.000)" => "oldLace",
				"RGBA(0.502, 0.502, 0.000, 1.000)" => "olive",
				"RGBA(0.420, 0.557, 0.137, 1.000)" => "oliveDrab",
				"RGBA(1.000, 0.647, 0.000, 1.000)" => "orange",
				"RGBA(1.000, 0.271, 0.000, 1.000)" => "orangeRed",
				"RGBA(0.855, 0.439, 0.839, 1.000)" => "orchid",
				"RGBA(0.933, 0.910, 0.667, 1.000)" => "paleGoldenRod",
				"RGBA(0.596, 0.984, 0.596, 1.000)" => "paleGreen",
				"RGBA(0.686, 0.933, 0.933, 1.000)" => "paleTurquoise",
				"RGBA(0.859, 0.439, 0.576, 1.000)" => "paleVioletRed",
				"RGBA(1.000, 0.937, 0.835, 1.000)" => "papayaWhip",
				"RGBA(1.000, 0.855, 0.725, 1.000)" => "peachPuff",
				"RGBA(0.804, 0.522, 0.247, 1.000)" => "peru",
				"RGBA(1.000, 0.753, 0.796, 1.000)" => "pink",
				"RGBA(0.867, 0.627, 0.867, 1.000)" => "plum",
				"RGBA(0.690, 0.878, 0.902, 1.000)" => "powderBlue",
				"RGBA(0.627, 0.125, 0.941, 1.000)" => "purple",
				"RGBA(0.400, 0.200, 0.600, 1.000)" => "rebeccaPurple",
				"RGBA(1.000, 0.000, 0.000, 1.000)" => "red",
				"RGBA(0.737, 0.561, 0.561, 1.000)" => "rosyBrown",
				"RGBA(0.255, 0.412, 0.882, 1.000)" => "royalBlue",
				"RGBA(0.545, 0.271, 0.075, 1.000)" => "saddleBrown",
				"RGBA(0.980, 0.502, 0.447, 1.000)" => "salmon",
				"RGBA(0.957, 0.643, 0.376, 1.000)" => "sandyBrown",
				"RGBA(0.180, 0.545, 0.341, 1.000)" => "seaGreen",
				"RGBA(1.000, 0.961, 0.933, 1.000)" => "seashell",
				"RGBA(0.627, 0.322, 0.176, 1.000)" => "sienna",
				"RGBA(0.753, 0.753, 0.753, 1.000)" => "silver",
				"RGBA(0.529, 0.808, 0.922, 1.000)" => "skyBlue",
				"RGBA(0.416, 0.353, 0.804, 1.000)" => "slateBlue",
				"RGBA(0.439, 0.502, 0.565, 1.000)" => "slateGray",
				"RGBA(1.000, 0.980, 0.980, 1.000)" => "snow",
				"RGBA(0.188, 0.682, 0.749, 1.000)" => "softBlue",
				"RGBA(0.549, 0.788, 0.141, 1.000)" => "softGreen",
				"RGBA(0.863, 0.192, 0.196, 1.000)" => "softRed",
				"RGBA(1.000, 0.933, 0.549, 1.000)" => "softYellow",
				"RGBA(0.000, 1.000, 0.498, 1.000)" => "springGreen",
				"RGBA(0.275, 0.510, 0.706, 1.000)" => "steelBlue",
				"RGBA(0.824, 0.706, 0.549, 1.000)" => "tan",
				"RGBA(0.000, 0.502, 0.502, 1.000)" => "teal",
				"RGBA(0.847, 0.749, 0.847, 1.000)" => "thistle",
				"RGBA(1.000, 0.388, 0.278, 1.000)" => "tomato",
				"RGBA(0.251, 0.878, 0.816, 1.000)" => "turquoise",
				"RGBA(0.933, 0.510, 0.933, 1.000)" => "violet",
				"RGBA(0.816, 0.125, 0.565, 1.000)" => "violetRed",
				"RGBA(0.961, 0.871, 0.702, 1.000)" => "wheat",
				"RGBA(1.000, 1.000, 1.000, 1.000)" => "white",
				"RGBA(0.961, 0.961, 0.961, 1.000)" => "whiteSmoke",
				"RGBA(1.000, 0.922, 0.016, 1.000)" => "yellow",
				"RGBA(0.604, 0.804, 0.196, 1.000)" => "yellowGreen",
				//"RGBA(1.000, 0.922, 0.016, 1.000)" => "yellowNice",
				_ => string.Empty,
			};
		}

		public static Color ColorStringToNamedColor(string colorString)
		{
			return colorString switch
			{
				"RGBA(0.9411765f, 0.9725491f, 1f, 1f)" => Color.aliceBlue,
				"RGBA(0.9803922f, 0.9215687f, 0.8431373f, 1f)" => Color.antiqueWhite,
				"RGBA(0.4980392f, 1f, 0.8313726f, 1f)" => Color.aquamarine,
				"RGBA(0.9411765f, 1f, 1f, 1f)" => Color.azure,
				"RGBA(0.9607844f, 0.9607844f, 0.8627452f, 1f)" => Color.beige,
				"RGBA(1f, 0.8941177f, 0.7686275f, 1f)" => Color.bisque,
				"RGBA(0f, 0f, 0f, 1f)" => Color.black,
				"RGBA(1f, 0.9215687f, 0.8039216f, 1f)" => Color.blanchedAlmond,
				"RGBA(0f, 0f, 1f, 1f)" => Color.blue,
				"RGBA(0.5411765f, 0.1686275f, 0.8862746f, 1f)" => Color.blueViolet,
				"RGBA(0.6470588f, 0.1647059f, 0.1647059f, 1f)" => Color.brown,
				"RGBA(0.8705883f, 0.7215686f, 0.5294118f, 1f)" => Color.burlywood,
				"RGBA(0.372549f, 0.6196079f, 0.627451f, 1f)" => Color.cadetBlue,
				"RGBA(0.4980392f, 1f, 0f, 1f)" => Color.chartreuse,
				"RGBA(0.8235295f, 0.4117647f, 0.1176471f, 1f)" => Color.chocolate,
				"RGBA(0f, 0f, 0f, 0f)" => Color.clear,
				"RGBA(1f, 0.4980392f, 0.3137255f, 1f)" => Color.coral,
				"RGBA(0.3921569f, 0.5843138f, 0.9294118f, 1f)" => Color.cornflowerBlue,
				"RGBA(1f, 0.9725491f, 0.8627452f, 1f)" => Color.cornsilk,
				"RGBA(0.8627452f, 0.07843138f, 0.2352941f, 1f)" => Color.crimson,
				"RGBA(0f, 1f, 1f, 1f)" => Color.cyan,
				"RGBA(0f, 0f, 0.5450981f, 1f)" => Color.darkBlue,
				"RGBA(0f, 0.5450981f, 0.5450981f, 1f)" => Color.darkCyan,
				"RGBA(0.7215686f, 0.5254902f, 0.04313726f, 1f)" => Color.darkGoldenRod,
				"RGBA(0.6627451f, 0.6627451f, 0.6627451f, 1f)" => Color.darkGray,
				"RGBA(0f, 0.3921569f, 0f, 1f)" => Color.darkGreen,
				"RGBA(0.7411765f, 0.7176471f, 0.4196079f, 1f)" => Color.darkKhaki,
				"RGBA(0.5450981f, 0f, 0.5450981f, 1f)" => Color.darkMagenta,
				"RGBA(0.3333333f, 0.4196079f, 0.1843137f, 1f)" => Color.darkOliveGreen,
				"RGBA(1f, 0.5490196f, 0f, 1f)" => Color.darkOrange,
				"RGBA(0.6f, 0.1960784f, 0.8000001f, 1f)" => Color.darkOrchid,
				"RGBA(0.5450981f, 0f, 0f, 1f)" => Color.darkRed,
				"RGBA(0.9137256f, 0.5882353f, 0.4784314f, 1f)" => Color.darkSalmon,
				"RGBA(0.5607843f, 0.7372549f, 0.5607843f, 1f)" => Color.darkSeaGreen,
				"RGBA(0.282353f, 0.2392157f, 0.5450981f, 1f)" => Color.darkSlateBlue,
				"RGBA(0.1843137f, 0.3098039f, 0.3098039f, 1f)" => Color.darkSlateGray,
				"RGBA(0f, 0.8078432f, 0.8196079f, 1f)" => Color.darkTurquoise,
				"RGBA(0.5803922f, 0f, 0.8274511f, 1f)" => Color.darkViolet,
				"RGBA(1f, 0.07843138f, 0.5764706f, 1f)" => Color.deepPink,
				"RGBA(0f, 0.7490196f, 1f, 1f)" => Color.deepSkyBlue,
				"RGBA(0.4117647f, 0.4117647f, 0.4117647f, 1f)" => Color.dimGray,
				"RGBA(0.1176471f, 0.5647059f, 1f, 1f)" => Color.dodgerBlue,
				"RGBA(0.6980392f, 0.1333333f, 0.1333333f, 1f)" => Color.firebrick,
				"RGBA(1f, 0.9803922f, 0.9411765f, 1f)" => Color.floralWhite,
				"RGBA(0.1333333f, 0.5450981f, 0.1333333f, 1f)" => Color.forestGreen,
				"RGBA(0.8627452f, 0.8627452f, 0.8627452f, 1f)" => Color.gainsboro,
				"RGBA(0.9725491f, 0.9725491f, 1f, 1f)" => Color.ghostWhite,
				"RGBA(1f, 0.8431373f, 0f, 1f)" => Color.gold,
				"RGBA(0.854902f, 0.6470588f, 0.1254902f, 1f)" => Color.goldenRod,
				//Duplicates gray5	"RGBA(0.5f, 0.5f, 0.5f, 1f)" => Color.gray,
				"RGBA(0.1f, 0.1f, 0.1f, 1f)" => Color.gray1,
				"RGBA(0.2f, 0.2f, 0.2f, 1f)" => Color.gray2,
				"RGBA(0.3f, 0.3f, 0.3f, 1f)" => Color.gray3,
				"RGBA(0.4f, 0.4f, 0.4f, 1f)" => Color.gray4,
				"RGBA(0.5f, 0.5f, 0.5f, 1f)" => Color.gray5,
				"RGBA(0.6f, 0.6f, 0.6f, 1f)" => Color.gray6,
				"RGBA(0.7f, 0.7f, 0.7f, 1f)" => Color.gray7,
				"RGBA(0.8f, 0.8f, 0.8f, 1f)" => Color.gray8,
				"RGBA(0.9f, 0.9f, 0.9f, 1f)" => Color.gray9,
				"RGBA(0f, 1f, 0f, 1f)" => Color.green,
				"RGBA(0.6784314f, 1f, 0.1843137f, 1f)" => Color.greenYellow,
				//Duplicates gray5	"RGBA(0.5f, 0.5f, 0.5f, 1f)" => Color.grey,
				"RGBA(0.9411765f, 1f, 0.9411765f, 1f)" => Color.honeydew,
				"RGBA(1f, 0.4117647f, 0.7058824f, 1f)" => Color.hotPink,
				"RGBA(0.8039216f, 0.3607843f, 0.3607843f, 1f)" => Color.indianRed,
				"RGBA(0.2941177f, 0f, 0.509804f, 1f)" => Color.indigo,
				"RGBA(1f, 1f, 0.9411765f, 1f)" => Color.ivory,
				"RGBA(0.9411765f, 0.9019608f, 0.5490196f, 1f)" => Color.khaki,
				"RGBA(0.9019608f, 0.9019608f, 0.9803922f, 1f)" => Color.lavender,
				"RGBA(1f, 0.9411765f, 0.9607844f, 1f)" => Color.lavenderBlush,
				"RGBA(0.4862745f, 0.9882354f, 0f, 1f)" => Color.lawnGreen,
				"RGBA(1f, 0.9803922f, 0.8039216f, 1f)" => Color.lemonChiffon,
				"RGBA(0.6784314f, 0.8470589f, 0.9019608f, 1f)" => Color.lightBlue,
				"RGBA(0.9411765f, 0.5019608f, 0.5019608f, 1f)" => Color.lightCoral,
				"RGBA(0.8784314f, 1f, 1f, 1f)" => Color.lightCyan,
				"RGBA(0.9333334f, 0.8666667f, 0.509804f, 1f)" => Color.lightGoldenRod,
				"RGBA(0.9803922f, 0.9803922f, 0.8235295f, 1f)" => Color.lightGoldenRodYellow,
				"RGBA(0.8274511f, 0.8274511f, 0.8274511f, 1f)" => Color.lightGray,
				"RGBA(0.5647059f, 0.9333334f, 0.5647059f, 1f)" => Color.lightGreen,
				"RGBA(1f, 0.7137255f, 0.7568628f, 1f)" => Color.lightPink,
				"RGBA(1f, 0.627451f, 0.4784314f, 1f)" => Color.lightSalmon,
				"RGBA(0.1254902f, 0.6980392f, 0.6666667f, 1f)" => Color.lightSeaGreen,
				"RGBA(0.5294118f, 0.8078432f, 0.9803922f, 1f)" => Color.lightSkyBlue,
				"RGBA(0.5176471f, 0.4392157f, 1f, 1f)" => Color.lightSlateBlue,
				"RGBA(0.4666667f, 0.5333334f, 0.6f, 1f)" => Color.lightSlateGray,
				"RGBA(0.6901961f, 0.7686275f, 0.8705883f, 1f)" => Color.lightSteelBlue,
				"RGBA(1f, 1f, 0.8784314f, 1f)" => Color.lightYellow,
				"RGBA(0.1960784f, 0.8039216f, 0.1960784f, 1f)" => Color.limeGreen,
				"RGBA(0.9803922f, 0.9411765f, 0.9019608f, 1f)" => Color.linen,
				"RGBA(1f, 0f, 1f, 1f)" => Color.magenta,
				"RGBA(0.6901961f, 0.1882353f, 0.3764706f, 1f)" => Color.maroon,
				"RGBA(0.4f, 0.8039216f, 0.6666667f, 1f)" => Color.mediumAquamarine,
				"RGBA(0f, 0f, 0.8039216f, 1f)" => Color.mediumBlue,
				"RGBA(0.7294118f, 0.3333333f, 0.8274511f, 1f)" => Color.mediumOrchid,
				"RGBA(0.5764706f, 0.4392157f, 0.8588236f, 1f)" => Color.mediumPurple,
				"RGBA(0.2352941f, 0.7019608f, 0.4431373f, 1f)" => Color.mediumSeaGreen,
				"RGBA(0.482353f, 0.4078432f, 0.9333334f, 1f)" => Color.mediumSlateBlue,
				"RGBA(0f, 0.9803922f, 0.6039216f, 1f)" => Color.mediumSpringGreen,
				"RGBA(0.282353f, 0.8196079f, 0.8000001f, 1f)" => Color.mediumTurquoise,
				"RGBA(0.7803922f, 0.08235294f, 0.5215687f, 1f)" => Color.mediumVioletRed,
				"RGBA(0.09803922f, 0.09803922f, 0.4392157f, 1f)" => Color.midnightBlue,
				"RGBA(0.9607844f, 1f, 0.9803922f, 1f)" => Color.mintCream,
				"RGBA(1f, 0.8941177f, 0.882353f, 1f)" => Color.mistyRose,
				"RGBA(1f, 0.8941177f, 0.7098039f, 1f)" => Color.moccasin,
				"RGBA(1f, 0.8705883f, 0.6784314f, 1f)" => Color.navajoWhite,
				"RGBA(0f, 0f, 0.5019608f, 1f)" => Color.navyBlue,
				"RGBA(0.9921569f, 0.9607844f, 0.9019608f, 1f)" => Color.oldLace,
				"RGBA(0.5019608f, 0.5019608f, 0f, 1f)" => Color.olive,
				"RGBA(0.4196079f, 0.5568628f, 0.1372549f, 1f)" => Color.oliveDrab,
				"RGBA(1f, 0.6470588f, 0f, 1f)" => Color.orange,
				"RGBA(1f, 0.2705882f, 0f, 1f)" => Color.orangeRed,
				"RGBA(0.854902f, 0.4392157f, 0.8392158f, 1f)" => Color.orchid,
				"RGBA(0.9333334f, 0.909804f, 0.6666667f, 1f)" => Color.paleGoldenRod,
				"RGBA(0.5960785f, 0.9843138f, 0.5960785f, 1f)" => Color.paleGreen,
				"RGBA(0.6862745f, 0.9333334f, 0.9333334f, 1f)" => Color.paleTurquoise,
				"RGBA(0.8588236f, 0.4392157f, 0.5764706f, 1f)" => Color.paleVioletRed,
				"RGBA(1f, 0.937255f, 0.8352942f, 1f)" => Color.papayaWhip,
				"RGBA(1f, 0.854902f, 0.7254902f, 1f)" => Color.peachPuff,
				"RGBA(0.8039216f, 0.5215687f, 0.2470588f, 1f)" => Color.peru,
				"RGBA(1f, 0.7529413f, 0.7960785f, 1f)" => Color.pink,
				"RGBA(0.8666667f, 0.627451f, 0.8666667f, 1f)" => Color.plum,
				"RGBA(0.6901961f, 0.8784314f, 0.9019608f, 1f)" => Color.powderBlue,
				"RGBA(0.627451f, 0.1254902f, 0.9411765f, 1f)" => Color.purple,
				"RGBA(0.4f, 0.2f, 0.6f, 1f)" => Color.rebeccaPurple,
				"RGBA(1f, 0f, 0f, 1f)" => Color.red,
				"RGBA(0.7372549f, 0.5607843f, 0.5607843f, 1f)" => Color.rosyBrown,
				"RGBA(0.254902f, 0.4117647f, 0.882353f, 1f)" => Color.royalBlue,
				"RGBA(0.5450981f, 0.2705882f, 0.07450981f, 1f)" => Color.saddleBrown,
				"RGBA(0.9803922f, 0.5019608f, 0.4470589f, 1f)" => Color.salmon,
				"RGBA(0.9568628f, 0.6431373f, 0.3764706f, 1f)" => Color.sandyBrown,
				"RGBA(0.1803922f, 0.5450981f, 0.3411765f, 1f)" => Color.seaGreen,
				"RGBA(1f, 0.9607844f, 0.9333334f, 1f)" => Color.seashell,
				"RGBA(0.627451f, 0.3215686f, 0.1764706f, 1f)" => Color.sienna,
				"RGBA(0.7529413f, 0.7529413f, 0.7529413f, 1f)" => Color.silver,
				"RGBA(0.5294118f, 0.8078432f, 0.9215687f, 1f)" => Color.skyBlue,
				"RGBA(0.4156863f, 0.3529412f, 0.8039216f, 1f)" => Color.slateBlue,
				"RGBA(0.4392157f, 0.5019608f, 0.5647059f, 1f)" => Color.slateGray,
				"RGBA(1f, 0.9803922f, 0.9803922f, 1f)" => Color.snow,
				"RGBA(0.1882353f, 0.682353f, 0.7490196f, 1f)" => Color.softBlue,
				"RGBA(0.5490196f, 0.7882354f, 0.1411765f, 1f)" => Color.softGreen,
				"RGBA(0.8627452f, 0.1921569f, 0.1960784f, 1f)" => Color.softRed,
				"RGBA(1f, 0.9333334f, 0.5490196f, 1f)" => Color.softYellow,
				"RGBA(0f, 1f, 0.4980392f, 1f)" => Color.springGreen,
				"RGBA(0.2745098f, 0.509804f, 0.7058824f, 1f)" => Color.steelBlue,
				"RGBA(0.8235295f, 0.7058824f, 0.5490196f, 1f)" => Color.tan,
				"RGBA(0f, 0.5019608f, 0.5019608f, 1f)" => Color.teal,
				"RGBA(0.8470589f, 0.7490196f, 0.8470589f, 1f)" => Color.thistle,
				"RGBA(1f, 0.3882353f, 0.2784314f, 1f)" => Color.tomato,
				"RGBA(0.2509804f, 0.8784314f, 0.8156863f, 1f)" => Color.turquoise,
				"RGBA(0.9333334f, 0.509804f, 0.9333334f, 1f)" => Color.violet,
				"RGBA(0.8156863f, 0.1254902f, 0.5647059f, 1f)" => Color.violetRed,
				"RGBA(0.9607844f, 0.8705883f, 0.7019608f, 1f)" => Color.wheat,
				"RGBA(1f, 1f, 1f, 1f)" => Color.white,
				"RGBA(0.9607844f, 0.9607844f, 0.9607844f, 1f)" => Color.whiteSmoke,
				"RGBA(1f, 0.92f, 0.016f, 1f)" => Color.yellow,
				"RGBA(0.6039216f, 0.8039216f, 0.1960784f, 1f)" => Color.yellowGreen,
				// Duplicate of yellow "RGBA(1f, 0.92f, 0.016f, 1f)" => Color.yellowNice,
				_ => Color.clear,
			};
		}

		public static Color ColorNameToNamedColor(string colorName)
		{
			return colorName switch
			{
				"aliceBlue" => Color.aliceBlue,
				"antiqueWhite" => Color.antiqueWhite,
				"aquamarine" => Color.aquamarine,
				"azure" => Color.azure,
				"beige" => Color.beige,
				"bisque" => Color.bisque,
				"black" => Color.black,
				"blanchedAlmond" => Color.blanchedAlmond,
				"blue" => Color.blue,
				"blueViolet" => Color.blueViolet,
				"brown" => Color.brown,
				"burlywood" => Color.burlywood,
				"cadetBlue" => Color.cadetBlue,
				"chartreuse" => Color.chartreuse,
				"chocolate" => Color.chocolate,
				"clear" => Color.clear,
				"coral" => Color.coral,
				"cornflowerBlue" => Color.cornflowerBlue,
				"cornsilk" => Color.cornsilk,
				"crimson" => Color.crimson,
				"cyan" => Color.cyan,
				"darkBlue" => Color.darkBlue,
				"darkCyan" => Color.darkCyan,
				"darkGoldenRod" => Color.darkGoldenRod,
				"darkGray" => Color.darkGray,
				"darkGreen" => Color.darkGreen,
				"darkKhaki" => Color.darkKhaki,
				"darkMagenta" => Color.darkMagenta,
				"darkOliveGreen" => Color.darkOliveGreen,
				"darkOrange" => Color.darkOrange,
				"darkOrchid" => Color.darkOrchid,
				"darkRed" => Color.darkRed,
				"darkSalmon" => Color.darkSalmon,
				"darkSeaGreen" => Color.darkSeaGreen,
				"darkSlateBlue" => Color.darkSlateBlue,
				"darkSlateGray" => Color.darkSlateGray,
				"darkTurquoise" => Color.darkTurquoise,
				"darkViolet" => Color.darkViolet,
				"deepPink" => Color.deepPink,
				"deepSkyBlue" => Color.deepSkyBlue,
				"dimGray" => Color.dimGray,
				"dodgerBlue" => Color.dodgerBlue,
				"firebrick" => Color.firebrick,
				"floralWhite" => Color.floralWhite,
				"forestGreen" => Color.forestGreen,
				"gainsboro" => Color.gainsboro,
				"ghostWhite" => Color.ghostWhite,
				"gold" => Color.gold,
				"goldenRod" => Color.goldenRod,
				"gray" => Color.gray,
				"gray1" => Color.gray1,
				"gray2" => Color.gray2,
				"gray3" => Color.gray3,
				"gray4" => Color.gray4,
				"gray5" => Color.gray5,
				"gray6" => Color.gray6,
				"gray7" => Color.gray7,
				"gray8" => Color.gray8,
				"gray9" => Color.gray9,
				"green" => Color.green,
				"greenYellow" => Color.greenYellow,
				"grey" => Color.grey,
				"honeydew" => Color.honeydew,
				"hotPink" => Color.hotPink,
				"indianRed" => Color.indianRed,
				"indigo" => Color.indigo,
				"ivory" => Color.ivory,
				"khaki" => Color.khaki,
				"lavender" => Color.lavender,
				"lavenderBlush" => Color.lavenderBlush,
				"lawnGreen" => Color.lawnGreen,
				"lemonChiffon" => Color.lemonChiffon,
				"lightBlue" => Color.lightBlue,
				"lightCoral" => Color.lightCoral,
				"lightCyan" => Color.lightCyan,
				"lightGoldenRod" => Color.lightGoldenRod,
				"lightGoldenRodYellow" => Color.lightGoldenRodYellow,
				"lightGray" => Color.lightGray,
				"lightGreen" => Color.lightGreen,
				"lightPink" => Color.lightPink,
				"lightSalmon" => Color.lightSalmon,
				"lightSeaGreen" => Color.lightSeaGreen,
				"lightSkyBlue" => Color.lightSkyBlue,
				"lightSlateBlue" => Color.lightSlateBlue,
				"lightSlateGray" => Color.lightSlateGray,
				"lightSteelBlue" => Color.lightSteelBlue,
				"lightYellow" => Color.lightYellow,
				"limeGreen" => Color.limeGreen,
				"linen" => Color.linen,
				"magenta" => Color.magenta,
				"maroon" => Color.maroon,
				"mediumAquamarine" => Color.mediumAquamarine,
				"mediumBlue" => Color.mediumBlue,
				"mediumOrchid" => Color.mediumOrchid,
				"mediumPurple" => Color.mediumPurple,
				"mediumSeaGreen" => Color.mediumSeaGreen,
				"mediumSlateBlue" => Color.mediumSlateBlue,
				"mediumSpringGreen" => Color.mediumSpringGreen,
				"mediumTurquoise" => Color.mediumTurquoise,
				"mediumVioletRed" => Color.mediumVioletRed,
				"midnightBlue" => Color.midnightBlue,
				"mintCream" => Color.mintCream,
				"mistyRose" => Color.mistyRose,
				"moccasin" => Color.moccasin,
				"navajoWhite" => Color.navajoWhite,
				"navyBlue" => Color.navyBlue,
				"oldLace" => Color.oldLace,
				"olive" => Color.olive,
				"oliveDrab" => Color.oliveDrab,
				"orange" => Color.orange,
				"orangeRed" => Color.orangeRed,
				"orchid" => Color.orchid,
				"paleGoldenRod" => Color.paleGoldenRod,
				"paleGreen" => Color.paleGreen,
				"paleTurquoise" => Color.paleTurquoise,
				"paleVioletRed" => Color.paleVioletRed,
				"papayaWhip" => Color.papayaWhip,
				"peachPuff" => Color.peachPuff,
				"peru" => Color.peru,
				"pink" => Color.pink,
				"plum" => Color.plum,
				"powderBlue" => Color.powderBlue,
				"purple" => Color.purple,
				"rebeccaPurple" => Color.rebeccaPurple,
				"red" => Color.red,
				"rosyBrown" => Color.rosyBrown,
				"royalBlue" => Color.royalBlue,
				"saddleBrown" => Color.saddleBrown,
				"salmon" => Color.salmon,
				"sandyBrown" => Color.sandyBrown,
				"seaGreen" => Color.seaGreen,
				"seashell" => Color.seashell,
				"sienna" => Color.sienna,
				"silver" => Color.silver,
				"skyBlue" => Color.skyBlue,
				"slateBlue" => Color.slateBlue,
				"slateGray" => Color.slateGray,
				"snow" => Color.snow,
				"softBlue" => Color.softBlue,
				"softGreen" => Color.softGreen,
				"softRed" => Color.softRed,
				"softYellow" => Color.softYellow,
				"springGreen" => Color.springGreen,
				"steelBlue" => Color.steelBlue,
				"tan" => Color.tan,
				"teal" => Color.teal,
				"thistle" => Color.thistle,
				"tomato" => Color.tomato,
				"turquoise" => Color.turquoise,
				"violet" => Color.violet,
				"violetRed" => Color.violetRed,
				"wheat" => Color.wheat,
				"white" => Color.white,
				"whiteSmoke" => Color.whiteSmoke,
				"yellow" => Color.yellow,
				"yellowGreen" => Color.yellowGreen,
				"yellowNice" => Color.yellowNice,
				_ => Color.clear,
			};
		}

		public enum ColorName
		{
			aliceBlue,
			antiqueWhite,
			aquamarine,
			azure,
			beige,
			bisque,
			black,
			blanchedAlmond,
			blue,
			blueViolet,
			brown,
			burlywood,
			cadetBlue,
			chartreuse,
			chocolate,
			clear,
			coral,
			cornflowerBlue,
			cornsilk,
			crimson,
			cyan,
			darkBlue,
			darkCyan,
			darkGoldenRod,
			darkGray,
			darkGreen,
			darkKhaki,
			darkMagenta,
			darkOliveGreen,
			darkOrange,
			darkOrchid,
			darkRed,
			darkSalmon,
			darkSeaGreen,
			darkSlateBlue,
			darkSlateGray,
			darkTurquoise,
			darkViolet,
			deepPink,
			deepSkyBlue,
			dimGray,
			dodgerBlue,
			firebrick,
			floralWhite,
			forestGreen,
			gainsboro,
			ghostWhite,
			gold,
			goldenRod,
			gray,
			gray1,
			gray2,
			gray3,
			gray4,
			gray5,
			gray6,
			gray7,
			gray8,
			gray9,
			green,
			greenYellow,
			grey,
			honeydew,
			hotPink,
			indianRed,
			indigo,
			ivory,
			khaki,
			lavender,
			lavenderBlush,
			lawnGreen,
			lemonChiffon,
			lightBlue,
			lightCoral,
			lightCyan,
			lightGoldenRod,
			lightGoldenRodYellow,
			lightGray,
			lightGreen,
			lightPink,
			lightSalmon,
			lightSeaGreen,
			lightSkyBlue,
			lightSlateBlue,
			lightSlateGray,
			lightSteelBlue,
			lightYellow,
			limeGreen,
			linen,
			magenta,
			maroon,
			mediumAquamarine,
			mediumBlue,
			mediumOrchid,
			mediumPurple,
			mediumSeaGreen,
			mediumSlateBlue,
			mediumSpringGreen,
			mediumTurquoise,
			mediumVioletRed,
			midnightBlue,
			mintCream,
			mistyRose,
			moccasin,
			navajoWhite,
			navyBlue,
			oldLace,
			olive,
			oliveDrab,
			orange,
			orangeRed,
			orchid,
			paleGoldenRod,
			paleGreen,
			paleTurquoise,
			paleVioletRed,
			papayaWhip,
			peachPuff,
			peru,
			pink,
			plum,
			powderBlue,
			purple,
			rebeccaPurple,
			red,
			rosyBrown,
			royalBlue,
			saddleBrown,
			salmon,
			sandyBrown,
			seaGreen,
			seashell,
			sienna,
			silver,
			skyBlue,
			slateBlue,
			slateGray,
			snow,
			softBlue,
			softGreen,
			softRed,
			softYellow,
			springGreen,
			steelBlue,
			tan,
			teal,
			thistle,
			tomato,
			turquoise,
			violet,
			violetRed,
			wheat,
			white,
			whiteSmoke,
			yellow,
			yellowGreen,
			yellowNice,
		};

		// Used in dev
		public static string GetColorStrings()
		{
			// ^\s*"([a-zA-Z]*\d?)" => (Color\.[a-zA-Z]*\d?),						//search
			// s += "\\"" + \2.ToString\(\) + "\\" => \\"\1\\",\n";             //replace
			//"RGBA(0.9411765f, 0.9725491f, 1f, 1f)" => "aliceBlue",			// wanted output	
			// s += "\"" + Color.aliceBlue.ToString() + "\" => \"aliceBlue\",\n"; //wanted codeline

			string s = "";
			s += "\"" + Color.aliceBlue.ToString() + "\" => \"aliceBlue\",\n";
			s += "\"" + Color.antiqueWhite.ToString() + "\" => \"antiqueWhite\",\n";
			s += "\"" + Color.aquamarine.ToString() + "\" => \"aquamarine\",\n";
			s += "\"" + Color.azure.ToString() + "\" => \"azure\",\n";
			s += "\"" + Color.beige.ToString() + "\" => \"beige\",\n";
			s += "\"" + Color.bisque.ToString() + "\" => \"bisque\",\n";
			s += "\"" + Color.black.ToString() + "\" => \"black\",\n";
			s += "\"" + Color.blanchedAlmond.ToString() + "\" => \"blanchedAlmond\",\n";
			s += "\"" + Color.blue.ToString() + "\" => \"blue\",\n";
			s += "\"" + Color.blueViolet.ToString() + "\" => \"blueViolet\",\n";
			s += "\"" + Color.brown.ToString() + "\" => \"brown\",\n";
			s += "\"" + Color.burlywood.ToString() + "\" => \"burlywood\",\n";
			s += "\"" + Color.cadetBlue.ToString() + "\" => \"cadetBlue\",\n";
			s += "\"" + Color.chartreuse.ToString() + "\" => \"chartreuse\",\n";
			s += "\"" + Color.chocolate.ToString() + "\" => \"chocolate\",\n";
			s += "\"" + Color.clear.ToString() + "\" => \"clear\",\n";
			s += "\"" + Color.coral.ToString() + "\" => \"coral\",\n";
			s += "\"" + Color.cornflowerBlue.ToString() + "\" => \"cornflowerBlue\",\n";
			s += "\"" + Color.cornsilk.ToString() + "\" => \"cornsilk\",\n";
			s += "\"" + Color.crimson.ToString() + "\" => \"crimson\",\n";
			s += "\"" + Color.cyan.ToString() + "\" => \"cyan\",\n";
			s += "\"" + Color.darkBlue.ToString() + "\" => \"darkBlue\",\n";
			s += "\"" + Color.darkCyan.ToString() + "\" => \"darkCyan\",\n";
			s += "\"" + Color.darkGoldenRod.ToString() + "\" => \"darkGoldenRod\",\n";
			s += "\"" + Color.darkGray.ToString() + "\" => \"darkGray\",\n";
			s += "\"" + Color.darkGreen.ToString() + "\" => \"darkGreen\",\n";
			s += "\"" + Color.darkKhaki.ToString() + "\" => \"darkKhaki\",\n";
			s += "\"" + Color.darkMagenta.ToString() + "\" => \"darkMagenta\",\n";
			s += "\"" + Color.darkOliveGreen.ToString() + "\" => \"darkOliveGreen\",\n";
			s += "\"" + Color.darkOrange.ToString() + "\" => \"darkOrange\",\n";
			s += "\"" + Color.darkOrchid.ToString() + "\" => \"darkOrchid\",\n";
			s += "\"" + Color.darkRed.ToString() + "\" => \"darkRed\",\n";
			s += "\"" + Color.darkSalmon.ToString() + "\" => \"darkSalmon\",\n";
			s += "\"" + Color.darkSeaGreen.ToString() + "\" => \"darkSeaGreen\",\n";
			s += "\"" + Color.darkSlateBlue.ToString() + "\" => \"darkSlateBlue\",\n";
			s += "\"" + Color.darkSlateGray.ToString() + "\" => \"darkSlateGray\",\n";
			s += "\"" + Color.darkTurquoise.ToString() + "\" => \"darkTurquoise\",\n";
			s += "\"" + Color.darkViolet.ToString() + "\" => \"darkViolet\",\n";
			s += "\"" + Color.deepPink.ToString() + "\" => \"deepPink\",\n";
			s += "\"" + Color.deepSkyBlue.ToString() + "\" => \"deepSkyBlue\",\n";
			s += "\"" + Color.dimGray.ToString() + "\" => \"dimGray\",\n";
			s += "\"" + Color.dodgerBlue.ToString() + "\" => \"dodgerBlue\",\n";
			s += "\"" + Color.firebrick.ToString() + "\" => \"firebrick\",\n";
			s += "\"" + Color.floralWhite.ToString() + "\" => \"floralWhite\",\n";
			s += "\"" + Color.forestGreen.ToString() + "\" => \"forestGreen\",\n";
			s += "\"" + Color.gainsboro.ToString() + "\" => \"gainsboro\",\n";
			s += "\"" + Color.ghostWhite.ToString() + "\" => \"ghostWhite\",\n";
			s += "\"" + Color.gold.ToString() + "\" => \"gold\",\n";
			s += "\"" + Color.goldenRod.ToString() + "\" => \"goldenRod\",\n";
			s += "\"" + Color.gray.ToString() + "\" => \"gray\",\n";
			s += "\"" + Color.gray1.ToString() + "\" => \"gray1\",\n";
			s += "\"" + Color.gray2.ToString() + "\" => \"gray2\",\n";
			s += "\"" + Color.gray3.ToString() + "\" => \"gray3\",\n";
			s += "\"" + Color.gray4.ToString() + "\" => \"gray4\",\n";
			s += "\"" + Color.gray5.ToString() + "\" => \"gray5\",\n";
			s += "\"" + Color.gray6.ToString() + "\" => \"gray6\",\n";
			s += "\"" + Color.gray7.ToString() + "\" => \"gray7\",\n";
			s += "\"" + Color.gray8.ToString() + "\" => \"gray8\",\n";
			s += "\"" + Color.gray9.ToString() + "\" => \"gray9\",\n";
			s += "\"" + Color.green.ToString() + "\" => \"green\",\n";
			s += "\"" + Color.greenYellow.ToString() + "\" => \"greenYellow\",\n";
			s += "\"" + Color.grey.ToString() + "\" => \"grey\",\n";
			s += "\"" + Color.honeydew.ToString() + "\" => \"honeydew\",\n";
			s += "\"" + Color.hotPink.ToString() + "\" => \"hotPink\",\n";
			s += "\"" + Color.indianRed.ToString() + "\" => \"indianRed\",\n";
			s += "\"" + Color.indigo.ToString() + "\" => \"indigo\",\n";
			s += "\"" + Color.ivory.ToString() + "\" => \"ivory\",\n";
			s += "\"" + Color.khaki.ToString() + "\" => \"khaki\",\n";
			s += "\"" + Color.lavender.ToString() + "\" => \"lavender\",\n";
			s += "\"" + Color.lavenderBlush.ToString() + "\" => \"lavenderBlush\",\n";
			s += "\"" + Color.lawnGreen.ToString() + "\" => \"lawnGreen\",\n";
			s += "\"" + Color.lemonChiffon.ToString() + "\" => \"lemonChiffon\",\n";
			s += "\"" + Color.lightBlue.ToString() + "\" => \"lightBlue\",\n";
			s += "\"" + Color.lightCoral.ToString() + "\" => \"lightCoral\",\n";
			s += "\"" + Color.lightCyan.ToString() + "\" => \"lightCyan\",\n";
			s += "\"" + Color.lightGoldenRod.ToString() + "\" => \"lightGoldenRod\",\n";
			s += "\"" + Color.lightGoldenRodYellow.ToString() + "\" => \"lightGoldenRodYellow\",\n";
			s += "\"" + Color.lightGray.ToString() + "\" => \"lightGray\",\n";
			s += "\"" + Color.lightGreen.ToString() + "\" => \"lightGreen\",\n";
			s += "\"" + Color.lightPink.ToString() + "\" => \"lightPink\",\n";
			s += "\"" + Color.lightSalmon.ToString() + "\" => \"lightSalmon\",\n";
			s += "\"" + Color.lightSeaGreen.ToString() + "\" => \"lightSeaGreen\",\n";
			s += "\"" + Color.lightSkyBlue.ToString() + "\" => \"lightSkyBlue\",\n";
			s += "\"" + Color.lightSlateBlue.ToString() + "\" => \"lightSlateBlue\",\n";
			s += "\"" + Color.lightSlateGray.ToString() + "\" => \"lightSlateGray\",\n";
			s += "\"" + Color.lightSteelBlue.ToString() + "\" => \"lightSteelBlue\",\n";
			s += "\"" + Color.lightYellow.ToString() + "\" => \"lightYellow\",\n";
			s += "\"" + Color.limeGreen.ToString() + "\" => \"limeGreen\",\n";
			s += "\"" + Color.linen.ToString() + "\" => \"linen\",\n";
			s += "\"" + Color.magenta.ToString() + "\" => \"magenta\",\n";
			s += "\"" + Color.maroon.ToString() + "\" => \"maroon\",\n";
			s += "\"" + Color.mediumAquamarine.ToString() + "\" => \"mediumAquamarine\",\n";
			s += "\"" + Color.mediumBlue.ToString() + "\" => \"mediumBlue\",\n";
			s += "\"" + Color.mediumOrchid.ToString() + "\" => \"mediumOrchid\",\n";
			s += "\"" + Color.mediumPurple.ToString() + "\" => \"mediumPurple\",\n";
			s += "\"" + Color.mediumSeaGreen.ToString() + "\" => \"mediumSeaGreen\",\n";
			s += "\"" + Color.mediumSlateBlue.ToString() + "\" => \"mediumSlateBlue\",\n";
			s += "\"" + Color.mediumSpringGreen.ToString() + "\" => \"mediumSpringGreen\",\n";
			s += "\"" + Color.mediumTurquoise.ToString() + "\" => \"mediumTurquoise\",\n";
			s += "\"" + Color.mediumVioletRed.ToString() + "\" => \"mediumVioletRed\",\n";
			s += "\"" + Color.midnightBlue.ToString() + "\" => \"midnightBlue\",\n";
			s += "\"" + Color.mintCream.ToString() + "\" => \"mintCream\",\n";
			s += "\"" + Color.mistyRose.ToString() + "\" => \"mistyRose\",\n";
			s += "\"" + Color.moccasin.ToString() + "\" => \"moccasin\",\n";
			s += "\"" + Color.navajoWhite.ToString() + "\" => \"navajoWhite\",\n";
			s += "\"" + Color.navyBlue.ToString() + "\" => \"navyBlue\",\n";
			s += "\"" + Color.oldLace.ToString() + "\" => \"oldLace\",\n";
			s += "\"" + Color.olive.ToString() + "\" => \"olive\",\n";
			s += "\"" + Color.oliveDrab.ToString() + "\" => \"oliveDrab\",\n";
			s += "\"" + Color.orange.ToString() + "\" => \"orange\",\n";
			s += "\"" + Color.orangeRed.ToString() + "\" => \"orangeRed\",\n";
			s += "\"" + Color.orchid.ToString() + "\" => \"orchid\",\n";
			s += "\"" + Color.paleGoldenRod.ToString() + "\" => \"paleGoldenRod\",\n";
			s += "\"" + Color.paleGreen.ToString() + "\" => \"paleGreen\",\n";
			s += "\"" + Color.paleTurquoise.ToString() + "\" => \"paleTurquoise\",\n";
			s += "\"" + Color.paleVioletRed.ToString() + "\" => \"paleVioletRed\",\n";
			s += "\"" + Color.papayaWhip.ToString() + "\" => \"papayaWhip\",\n";
			s += "\"" + Color.peachPuff.ToString() + "\" => \"peachPuff\",\n";
			s += "\"" + Color.peru.ToString() + "\" => \"peru\",\n";
			s += "\"" + Color.pink.ToString() + "\" => \"pink\",\n";
			s += "\"" + Color.plum.ToString() + "\" => \"plum\",\n";
			s += "\"" + Color.powderBlue.ToString() + "\" => \"powderBlue\",\n";
			s += "\"" + Color.purple.ToString() + "\" => \"purple\",\n";
			s += "\"" + Color.rebeccaPurple.ToString() + "\" => \"rebeccaPurple\",\n";
			s += "\"" + Color.red.ToString() + "\" => \"red\",\n";
			s += "\"" + Color.rosyBrown.ToString() + "\" => \"rosyBrown\",\n";
			s += "\"" + Color.royalBlue.ToString() + "\" => \"royalBlue\",\n";
			s += "\"" + Color.saddleBrown.ToString() + "\" => \"saddleBrown\",\n";
			s += "\"" + Color.salmon.ToString() + "\" => \"salmon\",\n";
			s += "\"" + Color.sandyBrown.ToString() + "\" => \"sandyBrown\",\n";
			s += "\"" + Color.seaGreen.ToString() + "\" => \"seaGreen\",\n";
			s += "\"" + Color.seashell.ToString() + "\" => \"seashell\",\n";
			s += "\"" + Color.sienna.ToString() + "\" => \"sienna\",\n";
			s += "\"" + Color.silver.ToString() + "\" => \"silver\",\n";
			s += "\"" + Color.skyBlue.ToString() + "\" => \"skyBlue\",\n";
			s += "\"" + Color.slateBlue.ToString() + "\" => \"slateBlue\",\n";
			s += "\"" + Color.slateGray.ToString() + "\" => \"slateGray\",\n";
			s += "\"" + Color.snow.ToString() + "\" => \"snow\",\n";
			s += "\"" + Color.softBlue.ToString() + "\" => \"softBlue\",\n";
			s += "\"" + Color.softGreen.ToString() + "\" => \"softGreen\",\n";
			s += "\"" + Color.softRed.ToString() + "\" => \"softRed\",\n";
			s += "\"" + Color.softYellow.ToString() + "\" => \"softYellow\",\n";
			s += "\"" + Color.springGreen.ToString() + "\" => \"springGreen\",\n";
			s += "\"" + Color.steelBlue.ToString() + "\" => \"steelBlue\",\n";
			s += "\"" + Color.tan.ToString() + "\" => \"tan\",\n";
			s += "\"" + Color.teal.ToString() + "\" => \"teal\",\n";
			s += "\"" + Color.thistle.ToString() + "\" => \"thistle\",\n";
			s += "\"" + Color.tomato.ToString() + "\" => \"tomato\",\n";
			s += "\"" + Color.turquoise.ToString() + "\" => \"turquoise\",\n";
			s += "\"" + Color.violet.ToString() + "\" => \"violet\",\n";
			s += "\"" + Color.violetRed.ToString() + "\" => \"violetRed\",\n";
			s += "\"" + Color.wheat.ToString() + "\" => \"wheat\",\n";
			s += "\"" + Color.white.ToString() + "\" => \"white\",\n";
			s += "\"" + Color.whiteSmoke.ToString() + "\" => \"whiteSmoke\",\n";
			s += "\"" + Color.yellow.ToString() + "\" => \"yellow\",\n";
			s += "\"" + Color.yellowGreen.ToString() + "\" => \"yellowGreen\",\n";
			s += "\"" + Color.yellowNice.ToString() + "\" => \"yellowNice\",\n";
			return s;
		}
		public static string ToName(this Color c)
		{
			string colorString = c.ToString();
			return ColorStringToName(colorString);
		}

	}

	

}