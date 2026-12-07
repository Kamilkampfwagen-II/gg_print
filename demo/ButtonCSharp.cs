using Godot;
using GGPrint;

public partial class ButtonCSharp : Button
{
	public override void _Ready()
	{
		Pressed += () =>
		{
			GG.Print("Greetings from C#");
			Helper.PrintGreen("Everthing is OK");
		};
	}
}

public static class Helper
{
	public static void PrintGreen(string text)
	{
		// stackDepth: 1 points to the caller of PrintGreen
		GG.Print($"[color=green]{text}", stackDepth: 1);
	}
}
