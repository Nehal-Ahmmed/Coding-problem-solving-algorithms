package oop_concepts.Encapsulation.access_modifiers

//default --> public
class public_private_modifier {


    class Student(var name: String) {
        public fun display() {   //it is public by default
            println("name: $name")
        }
    }

    class BankAccount(private var balance : Double){
        fun deposit(amount: Double){
            balance+=amount
            println("deposited $amount. Balance= $balance")
        }


        private fun password(){
            println("strong password")
        }
    }


    companion object {
        @JvmStatic
        fun main(args: Array<String>) {
            val s1 = Student("Nehal")
            s1.display()
            s1.name = "mehedi"
            s1.display()

            val bankAccount= BankAccount(400.0)
            bankAccount.deposit(300.0)

        }
    }
}