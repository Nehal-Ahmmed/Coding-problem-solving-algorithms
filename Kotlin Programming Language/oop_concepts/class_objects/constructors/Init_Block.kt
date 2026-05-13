package oop_concepts.class_objects.constructors

//Runs whenever an object is created (like a constructor body in Java).
class Init_Block {
    class Person(val name: String, val age: Int) {
        var race: String

        init {
            race = "Human"
        }

        fun displayInfo() {
            println("name: $name age: $age race: $race")
        }
    }

    companion object {
        @JvmStatic
        fun main(args: Array<String>) {
            val p1 = Person("Nehal", 21)
            p1.displayInfo()
        }
    }
}