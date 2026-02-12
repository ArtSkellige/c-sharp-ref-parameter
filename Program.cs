/*
This code demonstrates pass-by-reference using the 'ref' keyword.

Without 'ref', the method modifies a copy of the variable, leaving the original unchanged.
With 'ref', the method directly modifies the original variable.

Initial code:
int x = 5;

ChangeValue(x);

Console.WriteLine(x);

void ChangeValue(int value)
{
    value = 10;
}
*/

int x = 5;

ChangeValue(ref x);

Console.WriteLine(x);

void ChangeValue(ref int x)
{
    x = 10;
}