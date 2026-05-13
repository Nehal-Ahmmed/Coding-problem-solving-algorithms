package oop_concepts.class_objects

class Class1 {
    class Person {
        var name: String = "Nehal"
        var age: Int = 0

        fun displayInfo() {
            println("Name: $name , Age: $age")
        }
    }

    companion object {
        @JvmStatic
        fun main(args: Array<String>) {
            val person1 = Person()
            val person2 = Person()

            person1.displayInfo()
            person2.displayInfo()

            person1.name = "Mehedi"
            person1.age = 23

            person1.displayInfo()
        }
    }
}