using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdressbokInlämningsuppgift.Classes;

public class Kontakt
{
    public string Name, Address, Zipcode, Postaladdress, Phone, Epost;

    public Kontakt(string name, 
        string address, string zipcode,
        string postaladdress, string phone,
        string epost)
    {
        Name = name;
        Address = address;
        Zipcode = zipcode;
        Postaladdress = postaladdress;
        Phone = phone;
        Epost = epost;
    }

    public override string ToString()
    {
        return $"{Name},{Address},{Zipcode},{Postaladdress},{Phone},{Epost}";
    }
}
// test
public static class KontaktService
{
    private static string FilePath = @"C:\Users\manue\Desktop\File\lista.txt";

    // Cargar contactos
    public static List<Kontakt> LaddaKontakter()
    {
        if (!File.Exists(FilePath)) return new List<Kontakt>();

        return File.ReadAllLines(FilePath)
            .Select(line => line.Split(','))
            .Where(parts => parts.Length == 6)
            .Select(parts => new Kontakt(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5]))
            .ToList();
    }

    // Guardar contactos
    public static void SparaKontakter(List<Kontakt> kontakter)
    {
        File.WriteAllLines(FilePath, kontakter.Select(k => k.ToString()));
    }

    // Agregar contacto
    public static void LäggTillKontakt(Kontakt nyKontakt)
    {
        var kontakter = LaddaKontakter();
        kontakter.Add(nyKontakt);
        SparaKontakter(kontakter);
    }

    // Buscar contacto
    public static Kontakt SökKontakt(string namn)
    {
        return LaddaKontakter().FirstOrDefault(k => k.Name == namn);
    }

    // Actualizar contacto
    public static void UppdateraKontakt(string namn, TextBox textBoxAdress, Kontakt uppdateradKontakt)
    {
        var kontakter = LaddaKontakter();
        var index = kontakter.FindIndex(k => k.Name == namn);
        if (index != -1)
        {
            kontakter[index] = uppdateradKontakt;
            SparaKontakter(kontakter);
        }
    }

    // Eliminar contacto
    public static void TaBortKontakt(string namn)
    {
        var kontakter = LaddaKontakter();
        var kontaktAttTaBort = kontakter.FirstOrDefault(k => k.Name == namn);
        if (kontaktAttTaBort != null)
        {
            kontakter.Remove(kontaktAttTaBort);
            SparaKontakter(kontakter);
        }
    }
}