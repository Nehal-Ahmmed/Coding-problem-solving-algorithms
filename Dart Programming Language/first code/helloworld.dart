import 'dart:io';

void main(){
  print("hello world");
  stdout.writeln("what is your name? ");
  
  String? name = stdin.readLineSync();
  stdout.writeln("My name is $name");

  var age = stdin.readLineSync();
  stdout.writeln("My age is $age");
  
}