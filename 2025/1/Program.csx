/*
Theres a safe with a combination.
The safe has a Dial that goes LEFT or RIGHT, from 0 to 99.
Theres a document that tells us the instructions to open the safe.
L11 - Left 11 times.
R22 - Right 22 times.

The dial is a circle. so rotating left from 0 will result in 99
and rotating right from 99 will result in 0.

The dial starts at 50.

the password is how many times the dial pointed at 0.

Puzzle input:
https://adventofcode.com/2025/day/1/input

*/

List<string> instruction = [.. File.ReadAllLines("input.csv").Where(line => !string.IsNullOrWhiteSpace(line))];


const int initialPosition = 50;

int dial = initialPosition;
int timesAtZero = 0;

instruction.ForEach(instruction =>
{
   var (direction, ammount) = ParseInstruction(instruction);

   if (direction == 'L')
   {
      dial = (dial - ammount) % 100;
   }
   else
   {
      dial = (dial + ammount) % 100;
   }

   if (dial == 0)
   {
      timesAtZero++;
   }


});

Console.WriteLine(timesAtZero);




// helping functions

static (char direction, int ammount) ParseInstruction(string instruction)
{
   var direction = instruction[0];
   var ammount = int.Parse(instruction.Substring(1));
   return (direction, ammount);

}



