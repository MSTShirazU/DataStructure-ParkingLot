class CircularParking
{
    private Car[] parking;
    private int front;
    private int rear;
    private int count;
    private int size;

    public CircularParking(int size)
    {
        this.size = size;
        parking = new Car[size];
        front = 0;
        rear = -1;
        count = 0;
    }

    public string EnterCar(string plate)
    {
        if (count == size)
            return "Parking is full";

        if (FindCarIndex(plate) != -1)
            return "Car already exists";

        rear = (rear + 1) % size;
        parking[rear] = new Car(plate);
        count++;

        return $"Car entered at index {rear}";
    }

    public string ExitCar()
    {
        if (count == 0)
            return "Parking is empty";

        string plate = parking[front].Plate;
        int index = front;

        parking[front] = null;
        front = (front + 1) % size;
        count--;

        return $"Car {plate} exited from index {index}";
    }
    
    public string ShowParking()
    {
        string result = "";

        for (int i = 0; i < size; i++)
            result += $"[{(parking[i] == null ? " " : parking[i].Plate)}] ";

        result += $"\nFront: {front}\nRear: {rear}\nCount: {count}";
        return result;
    }

    private int FindCarIndex(string plate)
    {
        for (int i = 0; i < size; i++)
            if (parking[i] != null && parking[i].Plate == plate)
                return i;

        return -1;
    }
}