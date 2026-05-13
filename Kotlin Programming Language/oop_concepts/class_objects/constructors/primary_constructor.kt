package oop_concepts.class_objects.constructors

class primary_constructor {
    class person(var name: String, var age: Int) {
        fun displayInfo() {
            println("name=$name age=$age")
        }
    }

    companion object {
        @JvmStatic
        fun main(args: Array<String>) {
            val p1 = person("mehedi", 22)
            p1.displayInfo()

        }
    }
}
