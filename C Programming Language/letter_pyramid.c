#include<stdio.h>
int main()
{
    int n;
    printf("Enter a number=");
    scanf("%d",&n);
    int nsp=n-1;
    
    for(int i=1; i<=n; i++){
        int a=65;
        for(int k=1; k<=nsp; k++){
            printf("  ");
        }
        nsp--;
        for(int j=1; j<=i; j++){
            char ch=(char)a;
            printf("%c ",ch);
            a++;
        }
        int  b=a-1;
        for(int l=1; l<=i-1; l++){
           char chh=(char)(b-1);
            printf("%c ",chh);
            b--;
        }
        printf("\n");
    }

    


    
}