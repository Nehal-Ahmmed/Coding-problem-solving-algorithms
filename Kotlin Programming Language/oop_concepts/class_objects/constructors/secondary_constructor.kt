package oop_concepts.class_objects.constructors

class secondary_constructor {
    class Person(val brand: String) {
        var model: String = "unknown"

        constructor(brand: String, model: String) : this(brand) {
            this.model = model
        }
    }

    class Vehical(val model: String) {
        var type: String = ""

        constructor(type: String, model: String) : this(model = model) {
            this.type = type
        }
    }

    companion object {
        @JvmStatic
        fun main(args: Array<String>) {
            val p1 = Person("Rich")
            val v1 = Vehical("car", "toyota")
            println(p1)
        }
    }
}