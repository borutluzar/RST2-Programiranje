using CommonFunctions;
using DesignPatterns.StrategyPart3;
using System.Numerics;

namespace Generics
{
    enum GenericsSection
    {
        Basics = 1,
        GenericClass = 2,
        GenericFunction = 3,
        GenericExample = 4,
        Comparison = 5,
        StaticInterfaceMembers = 6,
        GenericMath = 7
    }

    /// <summary>
    /// Generiki (to so lahko razredi, strukture, vmesniki ali metode) 
    /// nam omogočajo definiranje enakega obnašanja za različne tipe,
    /// pri čemer jim tipe podamo kot parametre (v kljukastih oklepajih).
    /// Arh, Q39
    /// </summary>
    public class Program
    {
        static void Main()
        {
            var section = InterfaceFunctions.ChooseSection<GenericsSection>();
            switch (section)
            {
                case GenericsSection.Basics:
                    {
                        // Definirajmo generični vmesnik IUnique za enolične zapise, ki mu bomo kot parameter
                        // podali tip, ki ga naj lastnost ID vmesnika vrača.

                        // Najprej naredimo instanco razreda Citizen
                        IUnique<long> obcan = new Citizen(0101023500891);
                        Console.WriteLine($"ID občana {nameof(obcan)} je tipa {obcan.ID.GetType()}");

                        // In še instanco razreda Student
                        IUnique<int> student = new Student(35230001);
                        Console.WriteLine($"ID študenta {nameof(student)} je tipa {student.ID.GetType()}");
                    }
                    break;
                case GenericsSection.GenericClass:
                    {
                        // Če imamo generični razred, instanci podamo tip šele ob kreiranju

                        Article<long, int, string> macola = new(11112222112121, 0, "Moja super vrednost!");
                        Console.WriteLine($"ID artikla {nameof(macola)} je tipa {macola.ID.GetType()}");

                        Article<int, int, string> sponka = new Article<int, int, string>(12423, 1, "Nimam nobene vrednosti :(");
                        Console.WriteLine($"ID artikla {nameof(sponka)} je tipa {sponka.ID.GetType()}");
                    }
                    break;
                case GenericsSection.GenericFunction:
                    {
                        // Podobno lahko ustvarimo generične funkcije.
                        // Že ves čas na primer uporabljamo funkcijo
                        // ChooseSection iz razreda InterfaceFunctions
                        // Več primerov v Arh, Q40
                        var choice = InterfaceFunctions.ChooseSection<GenericsSection>();

                        // Ali pa razširitveno funkcijo WriteCollection
                        List<string> lstArticles = new List<string>() { "A", "B", "#", "D" };
                        var msg = lstArticles.WriteCollection();
                        Console.WriteLine(msg);
                    }
                    break;
                case GenericsSection.GenericExample:
                    {
                        ForeignSpeaker<SpeakForeignLanguageSoSo> negovorec = new ForeignSpeaker<SpeakForeignLanguageSoSo>();
                        negovorec.SpeakForeignGenericly();
                    }
                    break;
                case GenericsSection.Comparison:
                    {
                        GenericExamples.Comparison();
                    }
                    break;
                case GenericsSection.StaticInterfaceMembers:
                    {
                        GenericExamples.StaticInterfaceMembers();
                    }
                    break;
                case GenericsSection.GenericMath:
                    {
                        GenericExamples.GenericMath();
                    }
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Končano");
            Console.ReadLine();
        }
    }

    /// <summary>
    /// Generični vmesnik
    /// </summary>
    public interface IUnique<T>
    {
        public T ID { get; set; }
    }

    /// <summary>
    /// Razred, ki implementira vmesnik s tipom long
    /// </summary>
    public class Citizen : IUnique<long>
    {
        public Citizen(long emso)
        {
            ID = emso;
        }

        public long ID { get; set; }
    }

    /// <summary>
    /// Razred, ki implementira vmesnik s tipom int
    /// </summary>
    public class Student : IUnique<int>
    {
        public Student(int enrolmentNumber)
        {
            ID = enrolmentNumber;
        }

        public int ID { get; set; }
    }

    /// <summary>
    /// Lahko pa definiramo generični razred
    /// in instanci določimo tip šele takrat,
    /// ko jo kreiramo.
    /// </summary>
    public class Article<TId, TKey, TValue> : IUnique<TId>
    {
        public Article(TId articleID, TKey key, TValue value)
        {
            ID = articleID;
            KeyValue = (key, value);
        }

        public TId ID { get; set; }

        public (TKey Key, TValue Value) KeyValue { get; set; }

        public override string ToString()
        {
            return $"{ID}";
        }
    }


    public class ForeignSpeaker<T> where T : IForeignLanguageSpeaker, new()
    {
        public void SpeakForeignGenericly()
        {
            T objSpeaker = new T();
            objSpeaker.SpeakForeignLanguage("francoščina");
        }
    }

    public class GenericExamples
    {

        public static void Comparison()
        {
            Score first = new(10), second = new(20);
            Console.WriteLine(Maximum(first, second).Value); // 20
            Console.WriteLine(first.CompareTo(second) < 0); // True

            // Console.WriteLine(first > second); // IComparable<T> zagotavlja CompareTo, ne operatorja >.

            // Rezultat CompareTo je negativen, nič ali pozitiven; ni nujno natanko -1 ali 1.
            Console.WriteLine(MaximumByOperator(10, 20)); // 20; druga omejitev dejansko zagotovi operator >.
        }
        private static T Maximum<T>(T first, T second) where T : IComparable<T>
        {
            return first.CompareTo(second) >= 0 ? first : second;
        }

        private static T MaximumByOperator<T>(T first, T second) where T : IComparisonOperators<T, T, bool>
        {
            return first > second ? first : second;
        }

        private readonly struct Score(int value) : IComparable<Score>
        {
            public int Value { get; } = value;
            public int CompareTo(Score other) => Value.CompareTo(other.Value);
        }

        public static void StaticInterfaceMembers()
        {
            Console.WriteLine(Describe<Product>()); // Izdelek; različica 1
            Console.WriteLine(Describe<Service>()); // Storitev; različica 2

            ITypeInfo.Description();

            //Console.WriteLine(ITypeInfo.Name); // Abstraktnega statičnega člana ne kličemo neposredno na vmesniku.
            Console.WriteLine(Product.Name);
            
            // Console.WriteLine(Product.Version); ????
            // static interface ITypeInfo { }      // Vmesnik sam nima določila static.
            // Član pripada tipu; generična omejitev omogoči izbiro implementacije prek T.
        }
        public interface ITypeInfo
        {
            public static void Description()
            {
                Console.WriteLine("Primer implementacije statične funkcije v vmesniku.");
            }
            static abstract string Name { get; }
            static virtual int Version
            {
                get
                {
                    return 1;
                }
            }
        }

        private sealed class Product : ITypeInfo 
        { 
            public static string Name => "Izdelek";
        }
        private sealed class Service : ITypeInfo
        {
            public static string Name => "Storitev";
            public static int Version => 2;
        }
        private static string Describe<T>() where T : ITypeInfo => $"{T.Name}; različica {T.Version}";

        public static void GenericMath()
        {
            Console.WriteLine(Sum<int>(new[] { 1, 2, 3 })); // 6
            Console.WriteLine(Sum<decimal>(new[] { 1.5m, 2.5m })); // 4,0
            Console.WriteLine(Sum<int>(Array.Empty<int>())); // 0

            // INumber<T> združi pogodbe za številčne operacije.
            // Zero je enota za seštevanje,
            // ne domnevamo, da je default(T) prava ničla vsakega uporabniškega številčnega tipa.
            // Koda ne potrebuje dynamic, refleksije ali pretvarjanja vsega v double.
            Expect<OverflowException>(() => Sum<int>(new[] { int.MaxValue, 1 }));
        }

        private static T Sum<T>(IEnumerable<T> values) where T : INumber<T>
        {
            T result = T.Zero;
            foreach (T value in values)
            {
                result = checked(result + value);
            }
            return result;
        }

        public static T Test<T, U>(IEnumerable<T> values)
            where T : INumber<T>
            where U : class, IEquatable<T>, new()
        {
            T result = T.Zero;
            foreach (T value in values) result = checked(result + value);

            U instance = new U();
            return result;
        }

        public static void Expect<TException>(Action action) where TException : Exception
        {
            try { action(); }
            catch (TException)
            {
                Console.WriteLine($"Pričakovana izjema: {typeof(TException).Name}.");
                return;
            }
            throw new InvalidOperationException($"Pričakovali smo {typeof(TException).Name}.");
        }
    }
}