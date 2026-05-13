#include <stdio.h>
int main()
{
    int n=7;
    //printf("Enter a number=");
    //scanf("%d",&n);
    int nsp=n-1;
    int nst=1;
    
    for(int i=1; i<=n; i++){
        for(int j=1; j<=nsp; j++ ){
            printf("  ");
    }
    nsp--;
    int a=1;
    for(int k=1; k<=nst; k++){
        printf("%d ",a);
        a=a+2;
    }
    nst=nst+2;
    printf("\n");
    }
    
}