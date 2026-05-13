#include<stdio.h>//reverse of a string
#include<string.h>

int main(){
    char str[40];
    puts("Enter a string=");//puts is used for output instead of printf under the header file of string.h
    gets(str); //gets is used for input of an string(group of words) instead of scanf under the header file of string.h
    //scanf("%[^\n]s",str); Alternative
    int size=0;
    int k=0;
    while(str[k]!='\0'){
        size++;
        k++;
    }

    for(int i=0,j=size-1; i<=j; i++,j--){
        char temp=str[i];
        str[i]=str[j];
        str[j]=temp;

    }

    puts("The reverse of string is:");
    puts(str);
    return 0;
}