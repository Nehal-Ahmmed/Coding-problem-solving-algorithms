#include <stdio.h>
int main()
{
    int n;
    printf("Enter an odd number=");
    scanf("%d",&n);
    int nsp=1;
    int nst=n-1;

    for(int a=1; a<=2*n-1; a++){
            printf("* ");
        }
        printf("\n");
    for(int i=1; i<=n-1; i++){
        
        for(int j=1; j<=nst; j++ ){
            printf("* ");
        }
       
        for(int k=1; k<=nsp; k++){
            printf("  ");
        }
        nsp+=2;
         for(int j=1; j<=nst; j++ ){
            printf("* ");
    }
     nst--;
     printf("\n");
}
return 0;
}