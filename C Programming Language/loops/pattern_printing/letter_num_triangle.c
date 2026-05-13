#include<stdio.h>
int main()
{
    int n=5;
    //printf("Enter a number=");
    //scanf("%d",&n);
    for(int i=1; i<=n; i++){
        int a=1;
        if(i%2!=0){
            for(int j=1; j<=i; j++){
                printf("%d ",j);
            }
            printf("\n");
        }
        else {
            for(int j=1; j<=i; j++){
                char ch=(char)(a+64);
                printf("%c ",ch);
                a++;
            }
            printf("\n");
        }
    }
}