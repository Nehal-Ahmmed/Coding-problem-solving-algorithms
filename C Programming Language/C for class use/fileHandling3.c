#include<stdio.h>
int main(){
    FILE *file;
    file=fopen("nehal.txt","r");
char temp[100];
    while(fgets(temp,100,file)!=NULL){
        printf("%s",temp);
    }
}