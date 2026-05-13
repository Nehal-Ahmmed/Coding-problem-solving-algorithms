#include<stdio.h>
int main()
{
    int a;
    printf("Enter the integer value=");
    scanf("%d", &a);
    // if(a>0){
    //     printf("The  modulus velue is= %d",a);
    // }
    // int x;
    // if(a<0){
    //     x=a*(-1);
    //     printf("The  modulus velue is= %d", x);

    // }
    // if(a==0){
    //     printf("The value is = 0");
    // }

    if(a<0){
        a=a*(-1);
    }
    printf("The modulus value of is= %d",a);
    return 0;
}