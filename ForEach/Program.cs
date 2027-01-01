// foreach loop adalah loop yang lebih simpel dari for loop,
// dimana foreach loop digunakan untuk menelusuri setiap elemen dalam array atau koleksi data lainnya
// namun dia kuranng fleksibel dibandingkan for loop karena tidak bisa mengubah nilai dari elemen yang sedang ditelusuri
// semisal jika di for loop kita bisa i-- atau i+2, sedangkan di foreach tidak bisa


String[] consoles = { "Playstation", "Xbox", "Nintendo" };

foreach (String console in consoles)
{
    Console.WriteLine(console);
}

Console.ReadKey();