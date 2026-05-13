#include<stdio.h>
int main()
{
    int n=7;
   // printf("Enter a number=");
    //scanf("%d",&n);
    // for(int i=1; i<=n; i++){
    //     for (char j='A'; j<=n+64; j++){
    //         printf("%c ",j);
    //     }
    //     printf("\n");
    // }
    for(int i=1; i<=n; i++){
         int a=1;
         for(int j=1; j<=n; j++){
            int d=a+64;
            char ch=(char)d;
            printf("%c ",ch);
            a++;
         }
         printf("\n");
    }
}