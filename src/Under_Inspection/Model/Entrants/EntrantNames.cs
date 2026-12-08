using System;
using System.Collections.Generic;

namespace Under_Inspection.Models.Entrants;

internal static class EntrantNames
{
    private sealed record NamePool(
        string[] MaleGivenNames,
        string[] FemaleGivenNames,
        string[] OtherNames,
        string[]? FemaleOtherNames = null,
        bool FamilyNameFirst = false);

    private static readonly Dictionary<string, NamePool> Pools = new(StringComparer.OrdinalIgnoreCase)
    {
        // North America
        [DocumentProgression.American] = new(
            ["James", "Michael", "Daniel", "William", "Robert", "David"],
            ["Mary", "Elizabeth", "Sarah", "Jessica", "Patricia", "Jennifer"],
            ["Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis"]),

        ["Canadian"] = new(
            ["Michael", "David", "Brian", "Andrew", "Jean", "Daniel"],
            ["Sarah", "Michelle", "Jennifer", "Marie", "Louise", "Julie"],
            ["Smith", "Tremblay", "Roy", "Campbell", "Gagnon", "MacDonald", "Martin", "Cote"]),

        ["Mexican"] = new(
            ["Jose", "Juan", "Miguel", "Luis", "Carlos", "Francisco"],
            ["Maria", "Guadalupe", "Ana", "Patricia", "Rosa", "Carmen"],
            ["Hernandez", "Garcia", "Martinez", "Lopez", "Gonzalez", "Perez", "Sanchez", "Ramirez"]),

        // Europe
        ["French"] = new(
            ["Jean", "Michel", "Pierre", "Philippe", "Nicolas", "Alain"],
            ["Marie", "Nathalie", "Isabelle", "Sophie", "Julie", "Catherine"],
            ["Martin", "Bernard", "Thomas", "Petit", "Robert", "Richard", "Durand", "Dubois"]),

        ["German"] = new(
            ["Michael", "Thomas", "Andreas", "Stefan", "Martin", "Peter"],
            ["Anna", "Sabine", "Petra", "Julia", "Lena", "Claudia"],
            ["Mueller", "Schmidt", "Schneider", "Fischer", "Weber", "Meyer", "Wagner", "Becker"]),

        ["Italian"] = new(
            ["Giuseppe", "Antonio", "Francesco", "Giovanni", "Marco", "Luigi"],
            ["Maria", "Anna", "Rosa", "Elena", "Giulia", "Francesca"],
            ["Rossi", "Russo", "Ferrari", "Esposito", "Bianchi", "Romano", "Colombo", "Ricci"]),

        ["Spanish"] = new(
            ["Antonio", "Manuel", "Jose", "Francisco", "David", "Juan"],
            ["Maria", "Carmen", "Ana", "Isabel", "Lucia", "Pilar"],
            ["Garcia", "Rodriguez", "Gonzalez", "Fernandez", "Lopez", "Martinez", "Sanchez", "Perez"]),

        ["Portuguese"] = new(
            ["Joao", "Jose", "Antonio", "Manuel", "Pedro", "Francisco"],
            ["Maria", "Ana", "Isabel", "Catarina", "Teresa", "Sofia"],
            ["Silva", "Santos", "Ferreira", "Pereira", "Oliveira", "Costa", "Rodrigues", "Martins"]),

        ["Dutch"] = new(
            ["Jan", "Pieter", "Johan", "Willem", "Jeroen", "Hendrik"],
            ["Maria", "Johanna", "Anna", "Marieke", "Sanne", "Lisa"],
            ["de Jong", "Jansen", "de Vries", "van den Berg", "van Dijk", "Bakker", "Janssen", "Visser"]),

        ["Polish"] = new(
            ["Piotr", "Krzysztof", "Andrzej", "Tomasz", "Pawel", "Jan"],
            ["Anna", "Katarzyna", "Maria", "Agnieszka", "Magdalena", "Ewa"],
            ["Nowak", "Kowalski", "Wisniewski", "Wojcik", "Kowalczyk", "Mazur", "Krawczyk", "Kaczmarek"],
            FemaleOtherNames:
                ["Nowak", "Kowalska", "Wisniewska", "Wojcik", "Kowalczyk", "Mazur", "Krawczyk", "Kaczmarek"]),

        ["Swedish"] = new(
            ["Erik", "Lars", "Anders", "Mikael", "Johan", "Per"],
            ["Anna", "Maria", "Karin", "Eva", "Ingrid", "Lena"],
            ["Andersson", "Johansson", "Karlsson", "Nilsson", "Eriksson", "Larsson", "Olsson", "Persson"]),

        ["Irish"] = new(
            ["Patrick", "Michael", "Sean", "John", "Liam", "James"],
            ["Mary", "Anne", "Catherine", "Fiona", "Aoife", "Sarah"],
            ["Murphy", "Kelly", "O'Sullivan", "Walsh", "O'Brien", "Byrne", "Ryan", "O'Connor"]),

        ["Greek"] = new(
            ["Georgios", "Ioannis", "Dimitrios", "Nikolaos", "Konstantinos", "Panagiotis"],
            ["Maria", "Eleni", "Katerina", "Sofia", "Vasiliki", "Anna"],
            ["Papadopoulos", "Georgiou", "Nikolaidis", "Dimitriadis", "Ioannidis", "Antoniou", "Pappas", "Papadimitriou"],
            FemaleOtherNames:
                ["Papadopoulou", "Georgiou", "Nikolaidou", "Dimitriadou", "Ioannidou", "Antoniou", "Pappa", "Papadimitriou"]),

        ["British"] = new(
            ["James", "David", "Thomas", "Harry", "William", "John"],
            ["Emily", "Sarah", "Sophie", "Jessica", "Elizabeth", "Emma"],
            ["Smith", "Jones", "Taylor", "Brown", "Williams", "Wilson", "Evans", "Davies"]),

        [DocumentProgression.Russian] = new(
            ["Aleksandr", "Sergei", "Dmitry", "Andrei", "Alexei", "Vladimir"],
            ["Elena", "Olga", "Natalia", "Tatiana", "Irina", "Anna"],
            ["Ivanov", "Smirnov", "Kuznetsov", "Popov", "Sokolov", "Volkov", "Morozov", "Petrov"],
            FemaleOtherNames:
                ["Ivanova", "Smirnova", "Kuznetsova", "Popova", "Sokolova", "Volkova", "Morozova", "Petrova"]),

        // Asia
        [DocumentProgression.NorthKorean] = new(
            ["Chol-su", "Yong-ho", "Kwang-il", "Myong-il", "Song-ho", "Chang-ho"],
            ["Sun-hui", "Yong-suk", "Mi-gyong", "Hye-suk", "Ok-hui", "Un-gyong"],
            ["Kim", "Ri", "Pak", "Choe", "Kang", "Jong", "Han", "Mun"],
            FamilyNameFirst: true),

        ["South Korean"] = new(
            ["Min-su", "Ji-hoon", "Hyun-woo", "Jae-hyun", "Seung-ho", "Dong-hyun"],
            ["Ji-hye", "Su-jin", "Seo-yeon", "Eun-jung", "Mi-young", "Hye-jin"],
            ["Kim", "Lee", "Park", "Choi", "Jung", "Kang", "Cho", "Yoon"],
            FamilyNameFirst: true),

        ["Chinese"] = new(
            ["Wei", "Jian", "Lei", "Jun", "Yong", "Ming"],
            ["Jing", "Fang", "Yan", "Xia", "Min", "Xiuying"],
            ["Wang", "Li", "Zhang", "Liu", "Chen", "Yang", "Huang", "Zhao"],
            FamilyNameFirst: true),

        ["Japanese"] = new(
            ["Hiroshi", "Takeshi", "Takashi", "Kenji", "Makoto", "Daisuke"],
            ["Yoko", "Keiko", "Akiko", "Sachiko", "Yuko", "Megumi"],
            ["Sato", "Suzuki", "Takahashi", "Tanaka", "Ito", "Watanabe", "Yamamoto", "Nakamura"],
            FamilyNameFirst: true),

        ["Indian"] = new(
            ["Rajesh", "Amit", "Sanjay", "Sunil", "Vijay", "Ravi"],
            ["Priya", "Anita", "Sunita", "Pooja", "Lakshmi", "Asha"],
            ["Sharma", "Singh", "Patel", "Gupta", "Das", "Rao", "Iyer", "Verma"]),

        ["Filipino"] = new(
            ["Jose", "Antonio", "Reynaldo", "Rolando", "Danilo", "Eduardo"],
            ["Maria", "Jocelyn", "Teresita", "Lourdes", "Evelyn", "Maricel"],
            ["dela Cruz", "Garcia", "Reyes", "Ramos", "Mendoza", "Santos", "Flores", "Bautista"]),

        ["Vietnamese"] = new(
            ["Minh Tuan", "Quoc Huy", "Van Hung", "Tien Dung", "Huu Duc", "Thanh Nam"],
            ["Ngoc Anh", "Thu Huong", "Thanh Thao", "Thuy Linh", "Thu Trang", "Thi Hoa"],
            ["Nguyen", "Tran", "Le", "Pham", "Hoang", "Huynh", "Phan", "Vo"],
            FamilyNameFirst: true),

        ["Thai"] = new(
            ["Somchai", "Somsak", "Prasert", "Anan", "Sombat", "Wichai"],
            ["Suda", "Suwanna", "Siriwan", "Wanida", "Malee", "Suchada"],
            ["Saetang", "Saelim", "Saelee", "Srisuk", "Boonmee", "Saewong", "Wongchai", "Sukprasert"]),

        // Use familiar two-part Indonesian names.
        ["Indonesian"] = new(
            ["Agus", "Budi", "Ahmad", "Muhammad", "Joko", "Dedi"],
            ["Siti", "Sri", "Dewi", "Nurul", "Rina", "Fitri"],
            ["Wijaya", "Hidayat", "Santoso", "Setiawan", "Susanto", "Pratama", "Wibowo", "Saputra"],
            FemaleOtherNames:
                ["Sari", "Lestari", "Rahayu", "Wahyuni", "Ningsih", "Astuti", "Handayani", "Wulandari"]),

        // South America
        ["Brazilian"] = new(
            ["Jose", "Joao", "Antonio", "Francisco", "Carlos", "Paulo"],
            ["Maria", "Ana", "Francisca", "Adriana", "Juliana", "Patricia"],
            ["da Silva", "dos Santos", "de Oliveira", "Souza", "Rodrigues", "Ferreira", "Alves", "Pereira"]),

        ["Argentine"] = new(
            ["Juan", "Jose", "Carlos", "Luis", "Jorge", "Miguel"],
            ["Maria", "Ana", "Laura", "Graciela", "Patricia", "Claudia"],
            ["Gonzalez", "Rodriguez", "Gomez", "Fernandez", "Lopez", "Diaz", "Martinez", "Sosa"]),

        ["Chilean"] = new(
            ["Juan", "Jose", "Luis", "Carlos", "Jorge", "Manuel"],
            ["Maria", "Ana", "Carmen", "Claudia", "Patricia", "Francisca"],
            ["Gonzalez", "Munoz", "Rojas", "Diaz", "Perez", "Soto", "Contreras", "Silva"]),

        ["Colombian"] = new(
            ["Jose", "Luis", "Carlos", "Juan", "Jorge", "Andres"],
            ["Maria", "Ana", "Luz", "Sandra", "Claudia", "Patricia"],
            ["Rodriguez", "Martinez", "Garcia", "Gomez", "Lopez", "Gonzalez", "Hernandez", "Perez"]),

        ["Peruvian"] = new(
            ["Jose", "Juan", "Luis", "Carlos", "Jorge", "Miguel"],
            ["Maria", "Rosa", "Carmen", "Ana", "Luz", "Juana"],
            ["Quispe", "Flores", "Sanchez", "Rodriguez", "Garcia", "Rojas", "Huaman", "Mamani"]),

        ["Ecuadorian"] = new(
            ["Jose", "Luis", "Carlos", "Juan", "Jorge", "Manuel"],
            ["Maria", "Ana", "Carmen", "Rosa", "Patricia", "Lucia"],
            ["Garcia", "Sanchez", "Zambrano", "Lopez", "Rodriguez", "Vera", "Mendoza", "Torres"]),

        // Africa
        ["Egyptian"] = new(
            ["Mohamed", "Ahmed", "Mahmoud", "Mostafa", "Ali", "Hassan"],
            ["Fatma", "Mariam", "Amal", "Eman", "Mona", "Hoda"],
            ["Ibrahim", "Ahmed", "Hassan", "Ali", "Mahmoud", "Salem", "Hussein", "Sayed"]),

        ["Moroccan"] = new(
            ["Mohamed", "Ahmed", "Youssef", "Rachid", "Hamza", "Abdelkader"],
            ["Fatima", "Khadija", "Amina", "Zineb", "Salma", "Nadia"],
            ["Alaoui", "El Amrani", "Bennani", "Tazi", "Berrada", "Alami", "Idrissi", "Benjelloun"]),

        ["Ghanaian"] = new(
            ["Kwame", "Kofi", "Kwesi", "Kojo", "Yaw", "Kwaku"],
            ["Ama", "Akosua", "Abena", "Adwoa", "Yaa", "Afia"],
            ["Mensah", "Owusu", "Osei", "Asare", "Boateng", "Appiah", "Addo", "Adu"]),

        ["Nigerian"] = new(
            ["Emmanuel", "Samuel", "Chinedu", "Ibrahim", "Musa", "Adebayo"],
            ["Blessing", "Chioma", "Ngozi", "Aisha", "Fatima", "Funmi"],
            ["Okafor", "Okeke", "Eze", "Abdullahi", "Yusuf", "Bello", "Adeyemi", "Okoro"]),

        ["Senegalese"] = new(
            ["Mamadou", "Ibrahima", "Ousmane", "Modou", "Cheikh", "Moussa"],
            ["Fatou", "Aissatou", "Awa", "Mariama", "Khady", "Aminata"],
            ["Ndiaye", "Diop", "Fall", "Gueye", "Diouf", "Faye", "Sow", "Diallo"]),

        ["Cameroonian"] = new(
            ["Jean", "Paul", "Joseph", "Emmanuel", "Pierre", "Ahmadou"],
            ["Marie", "Jeanne", "Aissatou", "Pauline", "Therese", "Madeleine"],
            ["Ngono", "Kenfack", "Mbarga", "Nana", "Kengne", "Njoya", "Aboubakar", "Bouba"]),

        // The second name in this Ethiopian pool is the father's given name.
        ["Ethiopian"] = new(
            ["Abebe", "Getachew", "Kebede", "Tesfaye", "Alemayehu", "Tadesse"],
            ["Aster", "Almaz", "Tigist", "Genet", "Mulu", "Selamawit"],
            ["Bekele", "Kassa", "Kebede", "Tadesse", "Abebe", "Dawit", "Ayele", "Haile"]),

        ["Kenyan"] = new(
            ["John", "James", "David", "Peter", "Samuel", "Joseph"],
            ["Mary", "Grace", "Jane", "Esther", "Faith", "Mercy"],
            ["Mwangi", "Otieno", "Kamau", "Njoroge", "Ochieng", "Maina", "Omondi", "Kariuki"]),

        ["Tanzanian"] = new(
            ["Juma", "John", "Joseph", "Hassan", "Mohamed", "Emmanuel"],
            ["Asha", "Fatuma", "Mary", "Neema", "Halima", "Rehema"],
            ["Ramadhani", "Juma", "Mwinyi", "Msuya", "Mwakyusa", "Mushi", "Mrema", "Said"]),

        ["South African"] = new(
            ["Sipho", "Thabo", "Sibusiso", "John", "Johan", "Bongani"],
            ["Nomsa", "Thandi", "Nompumelelo", "Lerato", "Zanele", "Maria"],
            ["Dlamini", "Nkosi", "Ndlovu", "Khumalo", "Mokoena", "Botha", "van der Merwe", "Mkhize"]),

        // Oceania
        ["Australian"] = new(
            ["John", "David", "Michael", "Peter", "Robert", "James"],
            ["Margaret", "Mary", "Elizabeth", "Sarah", "Jessica", "Julie"],
            ["Smith", "Jones", "Williams", "Brown", "Wilson", "Taylor", "Anderson", "White"]),
    };

    internal static string CreateFullName(Random random, string nationality)
    {
        NamePool pool = Pools.TryGetValue(nationality, out NamePool? match)
            ? match
            : Pools[DocumentProgression.American];

        bool female = random.Next(2) == 0;
        string[] givenNames = female ? pool.FemaleGivenNames : pool.MaleGivenNames;
        string[] otherNames = female ? pool.FemaleOtherNames ?? pool.OtherNames : pool.OtherNames;

        string givenName = givenNames[random.Next(givenNames.Length)];
        string otherName = otherNames[random.Next(otherNames.Length)];

        return pool.FamilyNameFirst ? $"{otherName} {givenName}" : $"{givenName} {otherName}";
    }
}