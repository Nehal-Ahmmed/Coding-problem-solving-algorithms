//package pattern_printing;//hollow square
import java.util.Scanner;
public class pattern05 {
    public static void main(String[] args) {
        Scanner sc=new Scanner(System.in);
        System.out.print("Ente number of rows: ");
        int r=sc.nextInt();
        System.out.print("Ente number of colums: ");
        int c=sc.nextInt();
        for(int i=1; i<=r; i++){
            for(int j=1; j<=c; j++){
                if(i==1 || i==r) System.out.print("*");
                else{
                    if(j==1 || j==c) System.out.println("*");
                    else System.out.println(" ");
                }
            }
            System.out.println("\n");
        }
    }
}
