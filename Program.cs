string userChoose;
int indexFromIndexOf;
string userChooseInfo;
string skillEnter= "";
Random random = new Random();
List<string> infoOfPerson = new List<string>();
List<string> skillPerson = new List<string>();
StreamWriter infoPersonTxt = new StreamWriter(@"InfoPerson.txt", true);
Console.WriteLine("Привет, выбери один из пунктов");
Console.WriteLine("1. Бросить кубик");
Console.WriteLine("2. Заполнить свой профиль");
Console.WriteLine("3. Вывести информацию по моему профилю");
Console.WriteLine("4. Выход из консоли");
userChoose = Console.ReadLine();
while (userChoose == "")
{
    Console.WriteLine("bashou nahui");
    userChoose = Console.ReadLine();
}
while (userChoose == "1" || userChoose == "2" || userChoose == "3")
{
    if (userChoose == "1")
    {
        Console.WriteLine(random.Next(1, Convert.ToInt32(Console.ReadLine())));
    }
    if (userChoose == "2")
    {

        Console.WriteLine("Выберите что вы хотите добавить вашему персонажу");
        Console.WriteLine("1. Имя ");
        Console.WriteLine("2. Предистория ");
        Console.WriteLine("3. Умения ");
        Console.WriteLine("4. HP ");
        Console.WriteLine("5. MANA ");
        userChooseInfo = Console.ReadLine();
        switch (userChooseInfo)
        {
            case "1":
                Console.WriteLine("Введите имя персонажа:");
                infoOfPerson.Insert(0, Console.ReadLine());
                break;
            case "2":
                Console.WriteLine("Введите предисторию персонажа:");
                if (infoOfPerson[1] != null)
                {
                    Console.WriteLine("Вы уже ввели предисторию персонажа");
                    break;
                }
                infoOfPerson.Insert(1, Console.ReadLine());
                break;
            case "3":
                Console.WriteLine("Введите умения персонажа:");
                Console.WriteLine("Чтобы закончить ввод введите exit");
                while(skillEnter != "exit")
                {
                    skillEnter = Console.ReadLine();
                    if (skillEnter == "exit")
                        break;
                    skillPerson.Add(skillEnter);
                }
                
                break;
            case "4":
                Console.WriteLine("Введите HP персонажа:");
                if (infoOfPerson[2] != null)
                {
                    Console.WriteLine("Вы уже ввели HP персонажа");
                    break;
                }
                infoOfPerson.Insert(2, Console.ReadLine());
                break;
            case "5":
                Console.WriteLine("Введите MANA персонажа:");
                if (infoOfPerson[3] != null)
                {
                    Console.WriteLine("Вы уже ввели MANA персонажа");
                    break;
                }
                infoOfPerson.Insert(3, Console.ReadLine());
                break;
        }

    }
    if (userChoose == "3")
    {
        if (infoOfPerson == null) Console.WriteLine("Ничего не записано. Bashou nahui");
        else
        {
            for (int i = 0; i < infoOfPerson.Count; i++)
            {
                if (i == 0)
                    Console.WriteLine("1. Имя = " + infoOfPerson[i]);
                if (i == 1)
                {
                    Console.WriteLine("2. Предистория = " + infoOfPerson[i]);
                for (int j = 0; j< skillPerson.Count; j++)
                {
                    Console.WriteLine("3."+j+". Умения = " +  skillPerson[j]);
                }
                }
                if (i == 2)
                    Console.WriteLine("4. HP = " + infoOfPerson[i]);
                if (i == 3)
                    Console.WriteLine("5. Mana = " + infoOfPerson[i]);
            }


        }
    }
    if (userChoose == "4")
    {
        infoPersonTxt.Close();
        break;
        Environment.Exit(0);
    }
    Console.WriteLine("Привет, выбери один из пунктов");
    Console.WriteLine("1. Бросить кубик");
    Console.WriteLine("2. Заполнить свой профиль");
    Console.WriteLine("3. Вывести информацию по моему профилю");
    Console.WriteLine("4. Выход из консоли");
    userChoose = Console.ReadLine();
}