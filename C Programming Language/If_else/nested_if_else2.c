#include<stdio.h>//an inmteger divisible by 5& 3 but not divisible by 15.
int main ()
{
    // int n;
    // printf("num=");
    // scanf("%d", &n);
    // if(n%5==0 || n%3==0){
    //     if(n%15!=0){
    //         printf("This is correct number");
    //     }
    //      else 
    // printf("This is not correct number");
    // }
    // else 
    // printf("This is not correct number");
    // return 0;
     int n;
    printf("num=");
    scanf("%d", &n);
    if((n%5==0 || n%3==0) && n%15 !=0){//bracket neede as && dominates ||.
            printf("This is correct number");
        }
    else 
    printf("This is not correct number");
    return 0;
}