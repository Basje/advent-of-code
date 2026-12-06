using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Basje.AdventOfCode.Y2026.D05;

public class Day05 : Solution<string[]>
{
    protected override string[] ParseInput(string input)
    {
        return input
            .PerLine()
            .IgnoreEmptyLines()
            .First()
            .Split(' ')
            .Select(button => button.Trim('[', ']'))
            .ToArray();;
    }

    protected override object SolvePart1(string[] buttons)
    {
        var buttonPresses = new List<Func<string, string>>();

        foreach (var button in buttons)
        {
            Func<string, string> press = button switch
            {
                "bksp" => display 
                    => display.Length == 1 ? "0" : display[..^1],
                "oct" => display 
                    => Convert.ToString(int.Parse(display), 8),
                _ when Regex.IsMatch(button, @"^\d$") => display 
                    => display == "0" ? button : $"{display}{button}",
                _ when Regex.IsMatch(button, @"^\*\d$") => display 
                    => (int.Parse(display) * (button[1] - '0')).ToString(),
                _ when Regex.IsMatch(button, @"^\/\d$") => display 
                    => (int.Parse(display) / (button[1] - '0')).ToString(),
                _ when Regex.IsMatch(button, @"^\d\-\>\d$") => display 
                    => display.Replace(button[0], button[3]),
                _ 
                    => throw new NotImplementedException(),
            };
            
            buttonPresses.Add(press);
        }

        buttonPresses.Add(display => display);

        var numbers = new List<int>();

        for (var button1 = 0; button1 < buttons.Length; button1++)
        {
            for (var button2 = 0; button2 < buttons.Length; button2++)
            {
                for (var button3 = 0; button3 < buttons.Length; button3++)
                {
                    var display = "0";
                    display = buttonPresses[button1](display);
                    display = buttonPresses[button2](display);
                    display = buttonPresses[button3](display);
                    display = display == "" ? "0" : display;
                    numbers.Add(int.Parse(display));
                }
            }
        }
        
        return numbers.Distinct().Sum();
    }

    protected override object SolvePart2(string[] buttons)
    {
        return "DUMMY";
    }
}
