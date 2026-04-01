Siswa siswaobjd = new Siswa("Sasuke", "sasuk@gamil.com", "23232", "Siswa", "XPG5");
Guru guruobj = new Guru("Naruto", "narut@gmail.com", "45454", "Guru", "Mtk");

siswaobjd.Tampilkaninfo();
siswaobjd.SubmitTugas();

Console.WriteLine();

guruobj.Tampilkaninfo();
guruobj.NilaiTugas();

class User
{

    public string Nama;

    public string Email;

    public string Password;

    public string Role;

    public User(string nama, string email, string password, string role)
    {
        Nama = nama;
        Email = email;
        Password = password;
        Role = role;
    }

    public void Tampilkaninfo()
    {
        Console.WriteLine("Menampilkan info user....");
        Console.WriteLine($"Nama : {Nama}");
        Console.WriteLine($"Role : {Role}");
    }
}

class Siswa : User
{
    public string Classname;

    public Siswa(string nama, string email, string password, string role, string classname) : base(nama, email, password, role)

    {
        Classname = classname;
    }

    public void SubmitTugas()
    {
        Console.WriteLine($"Siswa {Nama} sudah mengumpulkan semua tugas");
    }
}

class Guru : User
{
    public string Mapel;

    public Guru(string nama, string email, string password, string role, string mapel) : base(nama, email, password, role)
    {
        Mapel = mapel;
    }

    public void NilaiTugas()
    {
        Console.WriteLine($"Guru {Nama} sudah menialai semua tugas {Mapel}");
    }

}