using BuisniesLayer;
using Contacts_Solution__class_library_;
using System;
using System.Data;

internal class Program
{
    // ─── Contact Methods ────────────────────────────────────────────────────────

    public static void FindContactById(int id)
    {
        ClsContact contact = ClsContact.FindContactById(id);
        if (contact != null)
        {
            Console.WriteLine(contact.FirstName);
            Console.WriteLine(contact.Lastname);
            Console.WriteLine(contact.Email);
            Console.WriteLine(contact.Phone);
            Console.WriteLine(contact.countryid);
            Console.WriteLine(contact.Address);
            Console.WriteLine(contact.DateOfBirth);
            Console.WriteLine(contact.imagepath == "" ? "(no image)" : contact.imagepath);
        }
        else
        {
            Console.WriteLine("Contact not found.");
        }
    }

    public static void AddContact()
    {
        ClsContact contact = new ClsContact();

        Console.Write("First Name: ");
        contact.FirstName = Console.ReadLine();

        Console.Write("Last Name: ");
        contact.Lastname = Console.ReadLine();

        Console.Write("Email: ");
        contact.Email = Console.ReadLine();

        Console.Write("Phone: ");
        contact.Phone = Console.ReadLine();

        Console.Write("Address: ");
        contact.Address = Console.ReadLine();

        Console.Write("Country ID: ");
        contact.countryid = int.Parse(Console.ReadLine());

        Console.Write("Date of Birth (yyyy-MM-dd): ");
        contact.DateOfBirth = DateTime.Parse(Console.ReadLine());

        Console.Write("Image Path: ");
        contact.imagepath = Console.ReadLine();

        if (contact.Save())
        {
            Console.WriteLine("Contact saved successfully.");
        }
        else
        {
            Console.WriteLine("Failed to save contact.");
        }
    }

    public static void UpdateContactById(int id)
    {
        ClsContact contact = ClsContact.FindContactById(id);

        if (contact == null)
        {
            Console.WriteLine("Contact not found.");
            return;
        }

        Console.Write("First Name: ");
        contact.FirstName = Console.ReadLine();

        Console.Write("Last Name: ");
        contact.Lastname = Console.ReadLine();

        Console.Write("Email: ");
        contact.Email = Console.ReadLine();

        Console.Write("Phone: ");
        contact.Phone = Console.ReadLine();

        Console.Write("Address: ");
        contact.Address = Console.ReadLine();

        Console.Write("Country ID: ");
        contact.countryid = int.Parse(Console.ReadLine());

        Console.Write("Date of Birth (yyyy-MM-dd): ");
        contact.DateOfBirth = DateTime.Parse(Console.ReadLine());

        Console.Write("Image Path: ");
        contact.imagepath = Console.ReadLine();

        if (contact.Save())
        {
            Console.WriteLine("Contact updated successfully.");
        }
        else
        {
            Console.WriteLine("Failed to update contact.");
        }
    }

    public static void DeleteContactById(int id)
    {
        if (ClsContact.Delete(id))
        {
            Console.WriteLine("Contact deleted successfully.");
        }
        else
        {
            Console.WriteLine("Could not delete contact.");
        }
    }

    public static void ListContacts()
    {
        DataTable dt = ClsContact.listContacts();
        foreach (DataRow row in dt.Rows)
        {
            Console.WriteLine(row["contactid"] + " " + row["firstname"] + " " + row["Lastname"]);
        }
    }

    public static void IsContactExist(int id)
    {
        if (ClsContact.IsContactExist(id))
        {
            Console.WriteLine("Contact exists.");
        }
        else
        {
            Console.WriteLine("Contact does not exist.");
        }
    }

    // ─── Country Methods ─────────────────────────────────────────────────────────

    public static void FindCountryById(int id)
    {
        ClsCountries country = ClsCountries.FindCountryByID(id);
        if (country != null)
        {
            Console.WriteLine(country.countryId);
            Console.WriteLine(country.countryName);
            Console.WriteLine(country.code);
            Console.WriteLine(country.PhoneCode);
        }
        else
        {
            Console.WriteLine("Country not found.");
        }
    }

    public static void FindCountryByName(string name)
    {
        ClsCountries country = ClsCountries.FindCountryByName(name);
        if (country != null)
        {
            Console.WriteLine(country.countryId);
            Console.WriteLine(country.countryName);
            Console.WriteLine(country.code);
            Console.WriteLine(country.PhoneCode);
        }
        else
        {
            Console.WriteLine("Country not found.");
        }
    }

    public static void AddCountry()
    {
        ClsCountries country = new ClsCountries();

        Console.Write("Country Name: ");
        country.countryName = Console.ReadLine();

        Console.Write("Code: ");
        country.code = Console.ReadLine();

        Console.Write("Phone Code: ");
        country.PhoneCode = Console.ReadLine();

        if (country.Save())
        {
            Console.WriteLine("Country added successfully.");
        }
        else
        {
            Console.WriteLine("Could not add country.");
        }
    }

    public static void UpdateCountry(int id)
    {
        ClsCountries country = ClsCountries.FindCountryByID(id);

        if (country == null)
        {
            Console.WriteLine("Country not found.");
            return;
        }

        Console.Write("Country Name: ");
        country.countryName = Console.ReadLine();

        Console.Write("Code: ");
        country.code = Console.ReadLine();

        Console.Write("Phone Code: ");
        country.PhoneCode = Console.ReadLine();

        if (country.Save())
        {
            Console.WriteLine("Country updated successfully.");
        }
        else
        {
            Console.WriteLine("Could not update country.");
        }
    }

    public static void DeleteCountryById(int id)
    {
        if (ClsCountries.Delete(id))
        {
            Console.WriteLine("Country deleted successfully.");
        }
        else
        {
            Console.WriteLine("Could not delete country.");
        }
    }

    public static void ListCountries()
    {
        DataTable dt = ClsCountries.ListCountries();
        foreach (DataRow row in dt.Rows)
        {
            Console.WriteLine(row["CountryID"] + " " + row["CountryName"] + " " + row["code"] + " " + row["PhoneCode"]);
        }
    }

    public static void DoesCountryExist(int id)
    {
        if (ClsCountries.Isexist(id))
        {
            Console.WriteLine("Country exists.");
        }
        else
        {
            Console.WriteLine("Country does not exist.");
        }
    }

    public static void DoesCountryExistByName(string name)
    {
        if (ClsCountries.IsexistByName(name))
        {
            Console.WriteLine("Country exists.");
        }
        else
        {
            Console.WriteLine("Country does not exist.");
        }
    }

    // ─── Menus ───────────────────────────────────────────────────────────────────

    static void ContactsMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n=== Contacts ===");
            Console.WriteLine("1. List all contacts");
            Console.WriteLine("2. Find contact by ID");
            Console.WriteLine("3. Check if contact exists");
            Console.WriteLine("4. Add contact");
            Console.WriteLine("5. Update contact");
            Console.WriteLine("6. Delete contact");
            Console.WriteLine("0. Back");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ListContacts();
                    break;
                case "2":
                    Console.Write("Contact ID: ");
                    FindContactById(int.Parse(Console.ReadLine()));
                    break;
                case "3":
                    Console.Write("Contact ID: ");
                    IsContactExist(int.Parse(Console.ReadLine()));
                    break;
                case "4":
                    AddContact();
                    break;
                case "5":
                    Console.Write("Contact ID: ");
                    UpdateContactById(int.Parse(Console.ReadLine()));
                    break;
                case "6":
                    Console.Write("Contact ID: ");
                    DeleteContactById(int.Parse(Console.ReadLine()));
                    break;
                case "0":
                    back = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void CountriesMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n=== Countries ===");
            Console.WriteLine("1. List all countries");
            Console.WriteLine("2. Find country by ID");
            Console.WriteLine("3. Find country by name");
            Console.WriteLine("4. Check if country exists by ID");
            Console.WriteLine("5. Check if country exists by name");
            Console.WriteLine("6. Add country");
            Console.WriteLine("7. Update country");
            Console.WriteLine("8. Delete country");
            Console.WriteLine("0. Back");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ListCountries();
                    break;
                case "2":
                    Console.Write("Country ID: ");
                    FindCountryById(int.Parse(Console.ReadLine()));
                    break;
                case "3":
                    Console.Write("Country Name: ");
                    FindCountryByName(Console.ReadLine());
                    break;
                case "4":
                    Console.Write("Country ID: ");
                    DoesCountryExist(int.Parse(Console.ReadLine()));
                    break;
                case "5":
                    Console.Write("Country Name: ");
                    DoesCountryExistByName(Console.ReadLine());
                    break;
                case "6":
                    AddCountry();
                    break;
                case "7":
                    Console.Write("Country ID: ");
                    UpdateCountry(int.Parse(Console.ReadLine()));
                    break;
                case "8":
                    Console.Write("Country ID: ");
                    DeleteCountryById(int.Parse(Console.ReadLine()));
                    break;
                case "0":
                    back = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    // ─── Entry Point ─────────────────────────────────────────────────────────────

    static void Main(string[] args)
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== Main Menu ===");
            Console.WriteLine("1. Contacts");
            Console.WriteLine("2. Countries");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ContactsMenu();
                    break;
                case "2":
                    CountriesMenu();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Goodbye.");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}