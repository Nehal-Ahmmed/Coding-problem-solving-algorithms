#include<stdio.h>//print all the calculations of a to the power b. 
int main()
{
    int a;
     int r=1;
    printf("enter the base=");
    scanf("%d",&a);
    int b;
    printf("enter the power=");
     scanf("%d",&b);
     for(int i=1; i<=b; i++){
       
        r=r*a;
        printf("\n%d to the power %d is=%d",a,i,r);
     }
    //  printf("the factor is=%d",r);

     return 0;
}