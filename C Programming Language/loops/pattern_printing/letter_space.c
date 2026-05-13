#include <stdio.h>
int main()
{
    int n=5;
   // printf("Enter a number=");
   // scanf("%d",&n);
    int nsp=n-1;
    int nst=1;
    
    for(int i=1; i<=n; i++){
        for(int j=1; j<=nsp; j++ ){
            printf("  ");
    }
    nsp--;
    int a=65;
    for(int k=1; k<=nst; k++){
       char ch=(char)a;
        printf("%c ",a);
        a=a+1;
    }
    nst=nst+2;
    printf("\n");
    }
    
}