package oop_concepts.`inheritance & abstraction`

class basics {

    open class Person(val name: String) {
        fun display() {
            print("name: $name ")
        }
    }

    class Student(val age: Int, val grade: Int, name: String) : Person(name) {
        lateinit var id: String

        constructor(age: Int, grade: Int, name: String, id: String) : this(age = age, grade = grade, name = name) {
            this.id = id
        }

        fun Display() {
            println("type: Student name: $name age: $age id: $id")
        }
    }

    companion object {
        @JvmStatic
        fun main(args: Array<String>) {
            val s1 = Student(20, 9, "nehal", "2304097")
            s1.Display()
        }
    }
}