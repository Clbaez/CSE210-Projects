using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("486 S Center Street", "Rexburg", "ID");
        Lecture lecture = new Lecture("Blacksmithing", "A lecture on the fundamentals of blacksmithing", "January 12, 2027", "6 PM", address1, "Lecture", "Mark Austin", 80);

        Address address2 = new Address("101 E Viking Street", "Rexburg", "ID");
        Reception reception = new Reception("MC Get-together", "A get-together for friends at the MC building", "January 16, 2027", "12 PM", address2, "Reception", "fakeemail@notreal.com");

        Address address3 = new Address("75 South 5th West", "Rexburg", "ID");
        OutdoorGathering outdoorGathering = new OutdoorGathering("Ultimate Frisbee", "A friendly game of Ultimate Frisbee", "April 1 2027", "10 AM", address3, "Outdoor Gathering", "Sunny");

        lecture.DisplayStandardDetails();
        lecture.DisplayFullDetails();
        lecture.DisplaySimpleDetails();

        reception.DisplayStandardDetails();
        reception.DisplayFullDetails();
        reception.DisplaySimpleDetails();

        outdoorGathering.DisplayStandardDetails();
        outdoorGathering.DisplayFullDetails();
        outdoorGathering.DisplaySimpleDetails();
    }
}