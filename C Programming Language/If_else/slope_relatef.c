#include<stdio.h>
int main()
{
    float x1, y1, x2, y2, x3,y3;
    printf("(x1,y1) =\t");
    scanf("%f %f", &x1, &y1);
    printf("(x2,y2) =\t");
    scanf("%f %f", &x2, &y2);
    printf("(x3,y3) =\t");
    scanf("%f %f", &x3, &y3);
    if(((y2-y1)/(x2-x1))==((y3-y2)/(x3-x2))){
        printf("THe points fall on one straight line");
    }
    else 
    printf("THe points do not fall on one straight line");
    
    return 0;
}