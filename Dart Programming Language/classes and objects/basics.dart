class Human{
  var name;
  int age;

  Human(this.name, this.age){
    print("This is a human class constructor");
  }

  void displayHumanInfo(){
    print("Name: $name");
    print("Age: $age");
  }
}

void main(){
  var human1 = new Human("Alice", 25);
  var human2 = Human("Bob", 30);

  human1.displayHumanInfo();
  human2.displayHumanInfo();
}