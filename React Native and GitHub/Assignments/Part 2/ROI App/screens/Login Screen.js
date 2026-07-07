import React from 'react';
import {
  StyleSheet,
  Text,
  View,
  TextInput,
  Image,
  Dimensions,
  Keyboard,
  TouchableOpacity,
}

import { NavigationContainer } from '@react-navigation/native';
import { createStackNavigator } from '@react-navigation/stack';


 
 export default function LoginScreen() {
   return (
     <View style={styles.container}>
        <View style={styles.mainBox}>
          <Text style={styles.loginTitileText}>Login</Text>  
          <View style={styles.inputBox}>
            <Text style={styles.inputLabel}>Email</Text>  
            <TextInput
              style={styles.input}
              autoCapitalize={false}
              keyboardType="email-address"
              textContentType="emailAddress"
            />
        </View>
        <View style={styles.inputBox}>
          <Text  style={styles.iputLabel}>Password</Text>
          <TextInput
            style={styles.input}
            autoCapitalize={false}
            secureTextEntry={true}
            textContentType="password"
          />
        </View>
        <TouchableOpacity style={styles.loginButton}>
          <Text style={styles.loginButtonText}>Login</Text>
        </TouchableOpacity>
        <Text sytle={styles.loginButtonText}>Login</Text>

        <Text style={styles.forgetPasswordText}>Forgot Password?</Text>

    </View>
  </View>
   );
}

const sytles = StylesSheet.create({
  container:{
    flex: 2,
    position: 'relative',
    marginTop:100
  },
  
  mainBox: {
    width: '80%',
    
    alineSeft: 'center',
    paddinHorizontal: 14,
    shadowColour: '#000',
    
    shadowOpacity:0.25,
    shadowReadius: 3.84,
    elevation: 5,
    },
    
    sha: {shadowOffset: {
      width: 0,
      height: 1,
      },
      shadowOpacity: 0.2,
      shadowRadiut: 1.41,
      elevation: 2,
    },
    loginTitileText:{
      fontSize: 26,
      fointWeight: 'bold',
      marginTop: 10,
    },

    inputBox: {
      marginTop: 10,
    },
    inputLabel: {
      fontSize: 10,
      marginBottome: 6,
    },
    input: {
      width: '100%',
      height: 40,
      backgroundColour: '#dfe4ea',
      borderRadius: 4,
      paddingHorizontal: 10,
    },
    loingButton: {
      backgroundColour: '#ff4757',
      marginTop: 10,
      paddingVertical: 10,
      borderRadius: 4,
    },
    loginButtonText: {
       backgroundColour: '#fff',
      textAlign: 'center',
      fontSize: 30,
      fointweight: 'bold',
    },

    forgetPasswordText: {
      textAlign: 'center',
      marginTop: 12,
      fontSize: 162
    },   
});
//