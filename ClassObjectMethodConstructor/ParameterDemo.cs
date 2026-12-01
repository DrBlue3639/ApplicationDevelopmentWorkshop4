public class ParameterDemo
{
    public int Increase(ref int number)
    {
        return number = number + 10;
    }
    public void GetFullName(out string fullname)
    {
        fullname = "Sudip Baral";
    }
    public int SumAll(params int [] numbers)
    {
        int sum = 0;
        foreach(int number in numbers)
        {
            sum += number;
        }
        return sum;

    }
}