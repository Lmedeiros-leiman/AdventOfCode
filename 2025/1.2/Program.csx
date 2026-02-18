/*
Harder variant of 1.

The dial is a circle, rotating from 0 to 99.
rotating left from 0 will result in 99
rotating right from 99 will result in 0.

count every time the dials passes through 0, not just when it lands on it.



Puzzle Input:
https://adventofcode.com/2025/day/1/input

Ideia:
The modulus (%) returns the final position
The sum of the total movement divided by dial capacity gives us the number of times it passed through 0.

*/

List<string> instruction = [.. File.ReadAllLines("input.csv").Where(line => !string.IsNullOrWhiteSpace(line))];


const int initialPosition = 50;
const int dialSize = 100;

int dial = initialPosition;
int timesAtZero = 0;

instruction.ForEach(instruction =>
{
   var (direction, ammount) = ParseInstruction(instruction);

   int previousDial = dial;

   Console.WriteLine($"\n--- Instruction: {instruction} ---");
   Console.WriteLine($"Current position: {previousDial}");
   Console.WriteLine($"Direction: {direction}, Amount: {ammount}");

   // compute how many times dial points at 0 during this rotation (counts clicks 1..ammount)
   int passes = 0;
   if (ammount > 0)
   {
      int k0;
      if (direction == 'R')
      {
         // first k in 1.. that makes (previousDial + k) % dialSize == 0
         k0 = (dialSize - (previousDial % dialSize)) % dialSize;
      }
      else
      {
         // first k in 1.. that makes (previousDial - k) % dialSize == 0
         k0 = (previousDial % dialSize);
      }
      if (k0 == 0) k0 = dialSize; // first hit is after a full dialSize clicks

      if (k0 <= ammount)
      {
         passes = 1 + (ammount - k0) / dialSize;
         Console.WriteLine($"Passed 0 during rotation: {passes} time(s) (first hit at click {k0})");
      }
      else
      {
         Console.WriteLine("Passed 0 during rotation: 0 time(s)");
      }
   }
   else
   {
      Console.WriteLine("Passed 0 during rotation: 0 time(s)");
   }

   // update dial position
   if (direction == 'L')
   {
      dial = ((previousDial - ammount) % dialSize + dialSize) % dialSize;
   }
   else
   {
      dial = (previousDial + ammount) % dialSize;
   }

   timesAtZero += passes;

   Console.WriteLine($"New position: {dial}");
   Console.WriteLine($"Total times passed through 0 so far: {timesAtZero}");
});

Console.WriteLine($"\n=== Final Result: {timesAtZero} ===");


// helping functions

static (char direction, int ammount) ParseInstruction(string instruction)
{
   var direction = instruction[0];
   var ammount = int.Parse(instruction.Substring(1));
   return (direction, ammount);

}
