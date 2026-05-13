#include<stdio.h>
int main()
{
    int n;
    //printf("Enter a number=");
    //scanf("%d",&n);

    int nst=n-1;
    int nsp=1;
    for(int a=1; a<=2*n-1; a++){
        printf("%d  ", a);
    }
    printf("\n");
    for(int i=1; i<=n-1; i++ ){
        int b=1;
        for(int j=1; j<=nst; j++){
            printf("%d  ",b);
            b++;
        }
        for(int k=1; k<=nsp; k++){
            printf("   ");
            b++;
        }
        nsp+=2;
        for(int j=1; j<=nst; j++){
            printf("%d  ",b);
            b++;
        }
        nst--;
        printf("\n");
    }

return 0;
}