namespace Basje.AdventOfCode.Y2026.D04;

public class Day04 : Solution<string[]>
{
    protected override string[] ParseInput(string input)
    {
        return input
            .PerLine()
            .IgnoreEmptyLines()
            .ToArray();
    }

    protected override object SolvePart1(string[] list)
    {
        var totalInstructions = 0;
        
        foreach (var barcode in list)
        {
            var barcodeSuccess = false;

            for (var instructionCount = 1; instructionCount <= barcode.Length && !barcodeSuccess; instructionCount++)
            {
                var positionSuccess = true;
                var patternCheck = new char[instructionCount];
                Array.Fill(patternCheck, '?');

                for (var position = 0; position < barcode.Length && positionSuccess; position++)
                {
                    if (barcode[position] == '?') continue;

                    if (patternCheck[position % instructionCount] == '?')
                    {
                        patternCheck[position % instructionCount] = barcode[position];
                        continue;
                    }

                    if (patternCheck[position % instructionCount] == barcode[position])
                    {
                        continue;
                    }
                    positionSuccess = false;
                }

                if (positionSuccess)
                {
                    totalInstructions += instructionCount;
                    barcodeSuccess = true;
                }
            }
        }
        
        return totalInstructions;
    }

    protected override object SolvePart2(string[] list)
    {
        var barcode = string.Join("", list);
        var barcodeSuccess = false;
        var instructionCount = 0;

        for (instructionCount = 1; instructionCount <= barcode.Length && !barcodeSuccess; instructionCount++)
        {
            var positionSuccess = true;
            var patternCheck = new char[instructionCount];
            Array.Fill(patternCheck, '?');

            for (var position = 0; position < barcode.Length && positionSuccess; position++)
            {
                if (barcode[position] == '?') continue;

                if (patternCheck[position % instructionCount] == '?')
                {
                    patternCheck[position % instructionCount] = barcode[position];
                    continue;
                }

                if (patternCheck[position % instructionCount] == barcode[position])
                {
                    continue;
                }

                positionSuccess = false;
            }

            if (positionSuccess)
            {
                barcodeSuccess = true;
            }
        }
        return instructionCount - 1;
    }
}
