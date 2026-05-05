using System;

class Veiculo
{
    private string matricula;
    private string marca;
    private string modelo;
    private int anoFabricacao;
    private double quilometragem;

    public Veiculo()
    {
        matricula = "";
        marca = "";
        modelo = "";
        anoFabricacao = 0;
        quilometragem = 0;
    }

    public Veiculo(string matricula, string marca, string modelo, int anoFabricacao, double quilometragem)
    {
        this.matricula = matricula;
        this.marca = marca;
        this.modelo = modelo;
        this.anoFabricacao = anoFabricacao;
        this.quilometragem = quilometragem;
    }

    public string Matricula
    {
        get { return matricula; }
        set { matricula = value; }
    }

    public string Marca
    {
        get { return marca; }
        set { marca = value; }
    }

    public string Modelo
    {
        get { return modelo; }
        set { modelo = value; }
    }

    public int AnoFabricacao
    {
        get { return anoFabricacao; }
        set { anoFabricacao = value; }
    }

    public double Quilometragem
    {
        get { return quilometragem; }
        set { quilometragem = value; }
    }

    public void ActualizarQuilometragem(double km)
    {
        if (km > 0)
            quilometragem += km;
        else
            Console.WriteLine("Valor invalido.");
    }

    public void ApresentarDados()
    {
        Console.WriteLine("Matricula: " + matricula);
        Console.WriteLine("Marca: " + marca);
        Console.WriteLine("Modelo: " + modelo);
        Console.WriteLine("Ano de Fabricacao: " + anoFabricacao);
        Console.WriteLine("Quilometragem: " + quilometragem + " km");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Veiculo v1 = new Veiculo("LD-12-34-AA", "Toyota", "Hilux", 2019, 20000);
        Veiculo v2 = new Veiculo("LD-98-76-BC", "Mitsubishi", "L200", 2018, 45000);
        Veiculo v3 = new Veiculo("LD-45-67-MZ", "Nissan", "Patrol", 2021, 12000);

        v1.ApresentarDados();
        v2.ApresentarDados();
        v3.ApresentarDados();

        v1.ActualizarQuilometragem(420);
        v2.ActualizarQuilometragem(1150);
        v3.ActualizarQuilometragem(310);

        Console.WriteLine("Apos alugueres:");
        Console.WriteLine();
        v1.ApresentarDados();
        v2.ApresentarDados();
        v3.ApresentarDados();

        Console.ReadKey();
    }
}