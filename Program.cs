class Program
{
	static void Main()
	{
		const int n = 20;
		var rnd = new Random();
		int[] tablica = new int[n];
		for (int i = 0; i < n; i++) tablica[i] = rnd.Next(-50, 51);

		Console.WriteLine("Tablica przed sortowaniem:");
		PrintArray(tablica);

		int[] posortowana = BucketSort(tablica);

		Console.WriteLine("\nTablica po sortowaniu:");
		PrintArray(posortowana);
	}

	static void PrintArray(int[] a)
	{
		if (a == null || a.Length == 0)
		{
			Console.WriteLine("<pusta>");
			return;
		}
		Console.WriteLine(string.Join(", ", a));
	}

	static int[] BucketSort(int[] tablica)
	{
		if (tablica == null) throw new ArgumentNullException(nameof(tablica));
		int n = tablica.Length;
		if (n <= 1) return (int[])tablica.Clone();

		int min = tablica[0], max = tablica[0];
		for (int i = 1; i < n; i++)
		{
			if (tablica[i] < min) min = tablica[i];
			if (tablica[i] > max) max = tablica[i];
		}

		int range = max - min + 1;

		int bucketCount = (int)Math.Sqrt(n);
		if (bucketCount <= 0) bucketCount = 1;

		var buckets = new List<int>[bucketCount];
		for (int i = 0; i < bucketCount; i++) buckets[i] = new List<int>();

		for (int i = 0; i < n; i++)
		{
			int index;
			if (range == 1) index = 0;
			else index = (int)((long)(tablica[i] - min) * (bucketCount - 1) / (range - 1));
			buckets[index].Add(tablica[i]);
		}

		var result = new List<int>(n);
		foreach (var b in buckets)
		{
			b.Sort();
			result.AddRange(b);
		}

		return result.ToArray();
	}
}


