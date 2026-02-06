using System;

Console.Write("Введите размер первого массива: ");
int n1 = int.Parse(Console.ReadLine()!);
int[] arr1 = new int[n1];
Console.WriteLine("Введите элементы первого массива:");
for (int i = 0; i < n1; i++) arr1[i] = int.Parse(Console.ReadLine()!);

Console.Write("Введите размер второго массива: ");
int n2 = int.Parse(Console.ReadLine()!);
int[] arr2 = new int[n2];
Console.WriteLine("Введите элементы второго массива:");
for (int i = 0; i < n2; i++) arr2[i] = int.Parse(Console.ReadLine()!);

IAggau sort1 = new SortArray(arr1);
IAggau sort2 = new SortArray(arr2);
Console.WriteLine($"SortArray1: {sort1}");
Console.WriteLine($"SortArray2: {sort2}");
IAggau union = sort1.Add(sort2);
Console.WriteLine($"Union: {union}");
sort1.Foreach();
sort2.Foreach();
union.Foreach();

Console.WriteLine();

IAggau xor1 = new XorArray(arr1);
IAggau xor2 = new XorArray(arr2);
Console.WriteLine($"XorArray1: {xor1}");
Console.WriteLine($"XorArray2: {xor2}");
IAggau xorResult = xor1.Add(xor2);
Console.WriteLine($"XOR: {xorResult}");
xor1.Foreach();
xor2.Foreach();
xorResult.Foreach();

interface IAggau
{
    IAggau Add(IAggau other);
    void Foreach();
    string ToString();
}

class AggauBase
{
    protected int[] data;

    public AggauBase(int[] data)
    {
        this.data = data ?? new int[0];
    }

    public override string ToString()
    {
        return $"[{string.Join(", ", data)}]";
    }
}

class SortArray : AggauBase, IAggau
{
    public SortArray(int[] data) : base(data) { }

    public IAggau Add(IAggau other)
    {
        var set = new HashSet<int>(this.data);
        set.UnionWith(((SortArray)other).data);
        return new SortArray(set.ToArray());
    }

    public void Foreach()
    {
        Array.Sort(this.data);
        Console.WriteLine("Sorted: " + this.ToString());
    }

    public new string ToString()
    {
        return base.ToString();
    }
}

class XorArray : AggauBase, IAggau
{
    public XorArray(int[] data) : base(data) { }

    public IAggau Add(IAggau other)
    {
        var otherData = ((XorArray)other).data;
        int[] result = new int[Math.Max(this.data.Length, otherData.Length)];
        int len = Math.Min(this.data.Length, otherData.Length);

        for (int i = 0; i < len; i++)
        {
            result[i] = this.data[i] ^ otherData[i];
        }

        if (this.data.Length > len)
        {
            Array.Copy(this.data, len, result, len, this.data.Length - len);
        }
        else if (otherData.Length > len)
        {
            Array.Copy(otherData, len, result, len, otherData.Length - len);
        }

        return new XorArray(result);
    }

    public void Foreach()
    {
        for (int i = 0; i < this.data.Length; i++)
        {
            this.data[i] = (int)Math.Sqrt(Math.Abs(this.data[i]));
        }
        Console.WriteLine("Sqrt roots: " + this.ToString());
    }

    public new string ToString()
    {
        return base.ToString();
    }
}