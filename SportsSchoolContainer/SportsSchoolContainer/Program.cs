using System;

namespace SportsSchoolContainer
{
	struct Sportsman
	{
		public int Number;
		public string FirstName;   
		public string LastName;    
		public int Age;
		public string Sport;       
		public double Result;

		public void Print()
		{
			Console.WriteLine($"{Number}, {FirstName} {LastName}, {Age}, {Sport}, {Result}");
		}
	}

	class DynamicContainer<T>
	{
		private T[] data;      
		private int size;      
		private int capacity;  

		public DynamicContainer(int initialCapacity = 4)
		{
			capacity = initialCapacity;
			data = new T[capacity];
			size = 0;
		}

		public void Add(T item)
		{
			if (size >= capacity)
			{
				capacity = capacity * 2;
				T[] newData = new T[capacity];
				Array.Copy(data, newData, size);
				data = newData;
			}
			data[size] = item;
			size++;
		}

		public T this[int index]
		{
			get
			{
				if (index < 0 || index >= size)
					throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");
				return data[index];
			}
			set
			{
				if (index < 0 || index >= size)
					throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");
				data[index] = value;
			}
		}

		public int Count
		{
			get { return size; }
		}

		public void RemoveAt(int index)
		{
			if (index < 0 || index >= size)
				throw new ArgumentOutOfRangeException(nameof(index), "RemoveAt: индекс вне диапазона");

			for (int i = index; i < size - 1; i++)
			{
				data[i] = data[i + 1];
			}
			size--;
			data[size] = default(T)!; 
		}

		public void Insert(int index, T item)
		{
			if (index < 0 || index > size)
				throw new ArgumentOutOfRangeException(nameof(index), "Insert: индекс вне диапазона");

			if (size >= capacity)
			{
				capacity = capacity * 2;
				T[] newData = new T[capacity];
				Array.Copy(data, newData, size);
				data = newData;
			}

			for (int i = size; i > index; i--)
			{
				data[i] = data[i - 1];
			}

			data[index] = item;
			size++;
		}
	}

	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("ЗАДАНИЕ №4");
			Console.WriteLine("Тест с 1000 целыми числами:\n");

			DynamicContainer<int> numbers = new DynamicContainer<int>();

			for (int i = 0; i < 1000; i++)
			{
				numbers.Add(i);
			}

			Console.WriteLine($"Элемент с индексом 0:   {numbers[0]}");
			Console.WriteLine($"Элемент с индексом 500: {numbers[500]}");
			Console.WriteLine($"Элемент с индексом 999: {numbers[999]}");
			Console.WriteLine($"Количество элементов:   {numbers.Count}");

			Console.WriteLine("\nВАРИАНТ 2");
			Console.WriteLine("Спортивная школа:\n");

			DynamicContainer<Sportsman> school = new DynamicContainer<Sportsman>();

			school.Add(new Sportsman { Number = 1, FirstName = "Иван", LastName = "Петров", Age = 16, Sport = "футбол", Result = 85.5 });
			school.Add(new Sportsman { Number = 2, FirstName = "Динара", LastName = "Гибадуллина", Age = 17, Sport = "плавание", Result = 92.3 });
			school.Add(new Sportsman { Number = 3, FirstName = "Алексей", LastName = "Сидоров", Age = 15, Sport = "баскетбол", Result = 78.0 });

			Console.WriteLine("Список всех спортсменов:");
			for (int i = 0; i < school.Count; i++)
			{
				school[i].Print();
			}

			Console.WriteLine("\nЗАДАНИЕ №5");
			Console.WriteLine("Удаляем спортсмена с индексом 1 (Динара Гибадуллина):");
			school.RemoveAt(1);

			Console.WriteLine("Список после удаления:");
			for (int i = 0; i < school.Count; i++)
			{
				school[i].Print();
			}

			Console.WriteLine("\nВставляем нового спортсмена на позицию 1:");
			school.Insert(1, new Sportsman { Number = 4, FirstName = "Мария", LastName = "Соколова", Age = 16, Sport = "теннис", Result = 88.0 });

			Console.WriteLine("Список после вставки:");
			for (int i = 0; i < school.Count; i++)
			{
				school[i].Print();
			}

			Console.WriteLine("\nПРОВЕРКА ГРАНИЦ");
			Console.WriteLine("Обработка исключений при неверных индексах:\n");

			try
			{
				Console.Write("Пробуем получить элемент с индексом 100: ");
				Console.WriteLine(school[100]);
			}
			catch (ArgumentOutOfRangeException e)
			{
				Console.WriteLine($"Ошибка: {e.Message}");
			}

			try
			{
				Console.Write("Пробуем удалить элемент с индексом 100: ");
				school.RemoveAt(100);
				Console.WriteLine("Успешно");
			}
			catch (ArgumentOutOfRangeException e)
			{
				Console.WriteLine($"Ошибка: {e.Message}");
			}

			try
			{
				Console.Write("Пробуем вставить элемент на позицию 100: ");
				school.Insert(100, new Sportsman { Number = 5, FirstName = "Тест", LastName = "Тестов", Age = 20, Sport = "тест", Result = 0 });
				Console.WriteLine("Успешно");
			}
			catch (ArgumentOutOfRangeException e)
			{
				Console.WriteLine($"Ошибка: {e.Message}");
			}

			Console.WriteLine("\nПрограмма завершена!");
			Console.WriteLine("\nНажмите Enter для выхода...");
			Console.ReadLine();
		}
	}
}