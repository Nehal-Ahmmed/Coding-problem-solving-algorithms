#include<stdio.h>
int main()
{
    
    int n=7;
    //printf("Enter a number=");
    //scanf("%d",&n);

    for(int i=1; i<=n; i++){
        int a=i-1;
        for(int l=1; l<=n-i; l++){
            printf("  ");}

        for (int j=1; j<=i; j++){
            printf("%d ",j);
        }
        for(int m=1; m<=i-1; m++){
            printf("%d ",a);
            a--;
        }
        
         printf("\n");


    }
}