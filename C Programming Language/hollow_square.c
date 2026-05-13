#include<stdio.h>
int main()
{
    int r=4,c=4;
      for(int i=1; i<=r; i++){
            for(int j=1; j<=c; j++){
                if(i==1 || i==r) System.out.print("*");
                else{
                    if(j==1 || j==c) System.println("*");
                    else printf(" ");
                }
            }
            System.out.println("\n");
        }
}