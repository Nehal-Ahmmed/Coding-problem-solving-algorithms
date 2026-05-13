#include<stdio.h>
int main()
{
    int cp, sp;//cp-cost price__sp-selling price
    printf("Enter C.P= ");
    scanf("%d",& cp);
    printf("Enter S.P= ");
    scanf("%d",& sp);
    if ( cp<sp){
        printf("\'Profit\'");
    }
    else
        printf("Loss");
    return 0;
}