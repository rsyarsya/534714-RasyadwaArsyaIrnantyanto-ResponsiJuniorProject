namespace Responsi;

class Developer
{   
    // encap: getter setter ngikut dari field private nama and porperty nama
    private string nama = "";
    public string Nama
    {
        get { return nama; }
        set { nama = value.Trim(); }
    }
    public int Fitur { get; set; }
    public int Bug { get; set; }
    public string Status { get; protected set; } = "";
}

// inheri: warisi properti developer, dibuat constructor bwt semua test status
class Fulltime : Developer
{
    public Fulltime() { Status = "Fulltime"; }
}

// inheri: the same as above tpi buat freelance
class Freelance : Developer
{
    public Freelance() { Status = "Freelance"; }
}