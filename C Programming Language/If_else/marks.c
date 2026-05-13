#include<stdio.h>//grades showing
int main()
{
    int a;
    printf("Enter your persentage=");
    scanf("%d", &a);
    if(a>=80){
        printf("A grade");
    }
    else if(a>=60){
        printf("B grade");
    }
    else if(a>=40){
        printf("C grade");
    }
    else 
    printf("D grade");
    return 0;

}