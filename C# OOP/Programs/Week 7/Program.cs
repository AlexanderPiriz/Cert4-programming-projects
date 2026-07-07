// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        Headchef headchef = new Headchef("Shalin", "Kitchen", "Pies");
        headchef.PrepareIngredients();
        headchef.CookDish();
        headchef.Deliver(); // call the deliver method to demonstrate polymorphism
        

        Baker baker = new Baker("Chris", "Cafe", "Cupcakes");
        baker.PrepareIngredients();
        baker.BakeBread();
        baker.Deliver(); // call the deliver method to demonstrate polymorphism

        Console.WriteLine(headchef.Name);
        Console.WriteLine(headchef.Location);
        Console.WriteLine(headchef.Speciality);

        Console.WriteLine(baker.Name);
        Console.WriteLine(baker.Location);
        Console.WriteLine(baker.Speciality);

    }
}

// Abstract class
abstract class Chef  //Parent class
{
    private string name;
    private string location;

    public Chef(string aname, string alocation)
    {
        name = aname;
        location = alocation;
    }

    public void PrepareIngredients()
    {
        Console.WriteLine("First Step: Chef prepares for the ingridients");
    }

    public virtual void Deliver()
    {
        Console.WriteLine("Chef deliver delicious dish");
    }

    public string Name
    {
        get { return name; }
        set {name = value;}
    }
    public string Location
    { 
        get { return location; }
        set { location = value;}
    }
}

class Headchef : Chef //Child class
{
    private string speciality;

    public Headchef(string name, string location, string aspeciality) : base(name, location)
    {
        speciality = aspeciality;
    }

    public void CookDish()
    {
        Console.WriteLine("Head Chef cooks a gourmet dish");
    }
    public override void Deliver()
    {
        Console.WriteLine("Head Chef deliver culinary dish");
    }

    public string Speciality
    {
        get { return speciality; }
        set { speciality = value; }
    }
}

class Baker : Chef //child class
{
    private string speciality;

    public Baker(string name, string location, string aspeciality) : base(name, location)
    {
        speciality = aspeciality;
    }

    public void BakeBread()
    {
        Console.WriteLine("Baker bakes fresh bread");
    }

    public override void Deliver()
    {
        Console.WriteLine("Bakes bakes delicious pastries and cupcakes");
    }
    public string Speciality
    {
        get { return speciality; }
        set { speciality = value; }
    }
}