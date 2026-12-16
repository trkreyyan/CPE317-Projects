using System;

namespace StudentRegister
{
    /// <summary>
    /// Ders kodunu ve kredi bilgisini tutan yapı (Stretch görevi).
    /// </summary>
    public struct CourseCode
    {
        /// <summary>Dersin kodu (Örn: CPE 317).</summary>
        public string Code;

        /// <summary>Dersin kredisi.</summary>
        public int Credits;

        /// <summary>
        /// Yeni bir CourseCode yapısı oluşturur.
        /// </summary>
        /// <param name="code">Ders kodu</param>
        /// <param name="credits">Ders kredisi</param>
        public CourseCode(string code, int credits)
        {
            Code = code;
            Credits = credits;
        }
    }

    /// <summary>
    /// Soyut (abstract) temel kişi sınıfı. Doğrudan nesne üretilemez.
    /// </summary>
    public abstract class Person
    {
        private string name;

        /// <summary>Alt sınıfların erişebileceği korunan (protected) bölüm bilgisi.</summary>
        protected string department;

        /// <summary>
        /// Kişinin adını döndürür veya ayarlar.
        /// </summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// Person temel sınıfının kurucu metodu.
        /// </summary>
        /// <param name="name">Kişinin adı</param>
        /// <param name="department">Bölüm adı</param>
        public Person(string name, string department)
        {
            this.name = name;
            this.department = department;
        }

        /// <summary>
        /// Alt sınıflar tarafından ezilmesi (override) zorunlu olan soyut açıklama metodu.
        /// </summary>
        public abstract void Describe();
    }

    /// <summary>
    /// Not eklendiğinde tetiklenecek olay (event) için delegate tanımı.
    /// </summary>
    /// <param name="msg">Bildirim mesajı</param>
    public delegate void MarkHandler(string msg);

    /// <summary>
    /// Person sınıfından türeyen Öğrenci sınıfı.
    /// </summary>
    public class Student : Person
    {
        private int mark;

        /// <summary>
        /// Geçerli bir not eklendiğinde tetiklenen olay.
        /// </summary>
        public event MarkHandler OnMarkAdded;

        /// <summary>
        /// Öğrencinin kayıtlı olduğu ders bilgisi (Struct kullanımı).
        /// </summary>
        public CourseCode Course { get; set; }

        /// <summary>
        /// Öğrencinin notu (0 ile 100 arasında olmalıdır).
        /// </summary>
        public int Mark
        {
            get { return mark; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    mark = value;
                    if (OnMarkAdded != null)
                    {
                        OnMarkAdded($"[EVENT] {Name} adlı öğrenciye {mark} notu başarıyla eklendi.");
                    }
                }
                else
                {
                    Console.WriteLine($"[HATA] {Name} için geçersiz not ({value})! Not 0-100 aralığında olmalıdır.");
                }
            }
        }

        /// <summary>
        /// Temel sınıfın (Person) kurucu metodunu çağıran Student kurucu metodu.
        /// </summary>
        /// <param name="name">Öğrenci adı</param>
        /// <param name="department">Bölüm adı</param>
        /// <param name="course">Ders bilgisi</param>
        public Student(string name, string department, CourseCode course) : base(name, department)
        {
            Course = course;
        }

        /// <summary>
        /// Öğrencinin adını, bölümünü, dersini ve notunu ekrana yazdırır.
        /// </summary>
        public override void Describe()
        {
            Console.WriteLine($"Öğrenci: {Name} | Bölüm: {department} | Ders: {Course.Code} ({Course.Credits} Kredi) | Not: {Mark}");
        }
    }

    /// <summary>
    /// Ana program sınıfı.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Olay tetiklendiğinde çalışacak dinleyici (subscriber) metot.
        /// </summary>
        /// <param name="message">Gelen olay mesajı</param>
        public static void ShowNotification(string message)
        {
            Console.WriteLine(message);
        }

        /// <summary>
        /// Uygulamanın giriş noktası.
        /// </summary>
        /// <param name="args">Komut satırı argümanları</param>
        public static void Main(string[] args)
        {
            CourseCode cpe317 = new CourseCode("CPE 317", 4);

            // 1. Öğrenci oluşturuluyor ve olaya abone olunuyor
            Student s1 = new Student("Reyyan", "Computer Engineering", cpe317);
            s1.OnMarkAdded += ShowNotification;
            s1.Mark = 92; // Geçerli not -> Event 1 kez tetiklenir

            // 2. Öğrenci oluşturuluyor ve olaya abone olunuyor
            Student s2 = new Student("Ahmet", "Computer Engineering", cpe317);
            s2.OnMarkAdded += ShowNotification;
            s2.Mark = 150; // Geçersiz not -> Reddedilir, event tetiklenmez
            s2.Mark = 85;  // Geçerli not -> Event 1 kez tetiklenir

            Console.WriteLine("\n--- Öğrenci Kayıt Özeti ---");
            s1.Describe();
            s2.Describe();

            Console.ReadKey();
        }
    }
}